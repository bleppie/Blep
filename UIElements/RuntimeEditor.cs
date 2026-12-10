using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;
using Unity.Mathematics;

namespace Blep {

// MemberAccessor: a uniform get/set abstraction over fields, properties,
// list/array elements and nested struct members. Its key job is write-back: if
// the "owner" object a value came from is itself a value type (a struct sitting
// inside a parent), setting a member on it mutates a *boxed copy*, so we must
// push that copy back up through the parent accessor as well. Each accessor's
// Set closure does this check, so the write-back chains correctly no matter how
// deep the nesting goes.
public class MemberAccessor {
    public MemberInfo member { get; set; } // null for list/array items / synthetic accessors
    public Type type { get; set; }
    public Func<object> getMethod { get; set; }
    public Action<object> setMethod { get; set; }

    public object Get() => getMethod();
    public T Get<T>() {
        var result = Get();
        if (result == null && type.IsValueType)
            result = Activator.CreateInstance(type);
        return (T) result;
    }
    public void Set(object value) => setMethod(value);

    public bool canRead  => getMethod != null;
    public bool canWrite => setMethod != null;
}

/// Builds a runtime (UI Toolkit) editor for the fields and properties of a UnityEngine.Object,
/// using reflection. Mirrors a subset of what the default Unity Inspector does, but works
/// outside the editor (no UnityEditor namespace dependency).
[UxmlElement]
public partial class RuntimeEditor : VisualElement {

    private MemberTypes _memberTypes =
        MemberTypes.Field | MemberTypes.Property;

    private BindingFlags _memberFlags =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    private object _target;

    public Action onValueChanged { get; set; }

    [UxmlAttribute]
    public MemberTypes memberTypes {
        get => _memberTypes;
        set {
            _memberTypes = value;
            _Rebuild();
        }
    }

    [UxmlAttribute]
    public BindingFlags memberFlags {
        get => _memberFlags;
        set {
            _memberFlags = value;
            _Rebuild();
        }
    }

    public object target {
        get => _target;
        set {
            _target = value;
            _Rebuild();
        }
    }

    public RuntimeEditor() {
        _Rebuild();
    }

    private void _Rebuild() {
        Clear();//VisualElementClearOptions.RecursiveReleaseResources);
        if (_target != null) {
            _BuildMembersInto(this, null, _target.GetType());
        }
        VisualElement parent = this;
        while (parent != null) {
            MarkDirtyRepaint();
            parent = parent.parent;
        }
    }

    private void _BuildMembersInto(VisualElement container, MemberAccessor parentAccessor, Type type) {
        var members = new List<MemberInfo>();
        if (_memberTypes.HasFlag(MemberTypes.Field))
            members.AddRange(type.GetFields(_memberFlags));
        if (_memberTypes.HasFlag(MemberTypes.Property))
            members.AddRange(type.GetProperties(_memberFlags));

        foreach (var member in members) {
            if (! _ShouldShow(member)) continue;

            var accessor = _CreateMemberAccessor(parentAccessor, member);
            string label = _Nicify(member.Name);
            VisualElement control = _BuildControlForAccessor(accessor, label);
            if (control != null) container.Add(control);
        }
    }

    private bool _ShouldShow(MemberInfo member) {
        if (Attribute.IsDefined(member, typeof(HideInInspector)))
            return false;
        if (_HasJsonIgnore(member))
            return false;

        // Ignore things in UE.Object
        if (member.DeclaringType == typeof(UnityEngine.Object))
            return false;

        if (member is FieldInfo field) {
            // Exclide static or literal fields
            if (field.IsStatic || field.IsLiteral)
                return false;

            // Exclide non-serialized fields
            if (Attribute.IsDefined(field, typeof(NonSerializedAttribute)))
                return false;

            // Must be public or serialized
            bool serializable = field.IsPublic || Attribute.IsDefined(field, typeof(SerializeField));
            return serializable;
        }

        if (member is PropertyInfo prop) {
            // Exclude indexers
            if (prop.GetIndexParameters().Length > 0)
                return false;

            // Must have public, non-static getter
            var getter = prop.GetGetMethod(true);
            if (getter == null || getter.IsStatic || ! getter.IsPublic)
                return false;

            // Must have public, non-static setter
            var setter = prop.GetSetMethod(true);
            if (setter == null || setter.IsStatic || ! setter.IsPublic)
                return false;

            return true;
        }

        return false;
    }

    // Check attribute *name* rather than type, so this works whether the
    // project uses Newtonsoft.Json, System.Text.Json, or...
    private bool _HasJsonIgnore(MemberInfo member) =>
        member.GetCustomAttributes()
            .Any(attr => attr.GetType().Name == "JsonIgnoreAttribute");

    // ---------------------------------------------------------------
    // Accessor construction
    // ---------------------------------------------------------------

    private MemberAccessor _CreateMemberAccessor(MemberAccessor parent, MemberInfo member) {
        object GetOwner() => parent != null ? parent.Get() : _target;

        if (member is FieldInfo fi) {
            Func<object> get = () => {
                object owner = GetOwner();
                return owner == null
                    ? _GetDefault(fi.FieldType)
                    : fi.GetValue(owner);
            };
            Action<object> set = (value) => {
                object owner = GetOwner();
                if (owner == null) return;
                fi.SetValue(owner, value);

                // Write-back: if the owner we just mutated is itself a value type held
                // by a parent accessor, push the mutated copy back up the chain.
                if (parent != null && owner.GetType().IsValueType) {
                    parent.Set(owner);
                }
            };

            return new MemberAccessor {
                getMethod = get,
                setMethod = set,
                type = fi.FieldType,
                member = member
            };
        }

        else if (member is PropertyInfo pi) {
            Func<object> get = () => {
                object owner = GetOwner();
                return owner == null
                    ? _GetDefault(pi.PropertyType)
                    : pi.GetValue(owner);
            };
            Action<object> set = ! pi.CanWrite ? null : (value) => {
                object owner = GetOwner();
                if (owner == null) return;
                pi.SetValue(owner, value);

                // Write-back: if the owner we just mutated is itself a value type held
                // by a parent accessor, push the mutated copy back up the chain.
                if (parent != null && owner.GetType().IsValueType) {
                    parent.Set(owner);
                }
            };

            return new MemberAccessor {
                getMethod = get,
                setMethod = set,
                type = pi.PropertyType,
                member = member
            };
        }

        return null;
    }

    private MemberAccessor _CreateListItemAccessor(MemberAccessor collectionAccessor,
                                                   int index, Type itemType) {
        Func<object> get = () => {
            var list = collectionAccessor.Get() as IList;
            return list != null && index < list.Count ? list[index] : _GetDefault(itemType);
        };

        Action<object> set = (value) => {
            var list = collectionAccessor.Get() as IList;
            if (list == null || index >= list.Count) return;
            list[index] = value;
            // List<T> and T[] are both reference types, so mutating an element in
            // place doesn't itself require write-back — but if the collection field
            // lives inside a struct, collectionAccessor.Set already handled that
            // when the collection was first created (see _BuildList / _BuildArray).
        };

        return new MemberAccessor {
            getMethod = get,
            setMethod = set,
            type = itemType,
            member = null
        };
    }

    private static object _GetDefault(Type t) =>
        t.IsValueType ? Activator.CreateInstance(t) : null;

    // ---------------------------------------------------------------
    // Control dispatch
    // ---------------------------------------------------------------

    private VisualElement _BuildControlForAccessor(MemberAccessor accessor, string label) {
        Type t = accessor.type;

        VisualElement result = t switch {
            _ when t.IsEnum => _BuildEnum(accessor, label),

            _ when t == typeof(bool) => _BuildBool(accessor, label),
            _ when t == typeof(int) => _BuildInt(accessor, label),
            _ when t == typeof(float) => _BuildFloat(accessor, label),
            _ when t == typeof(double) => _BuildDouble(accessor, label),
            _ when t == typeof(string) => _BuildString(accessor, label),

            _ when t == typeof(Color) => _BuildColor(accessor, label),

            _ when t == typeof(Vector2Int) => _BuildVector2Int(accessor, label),
            _ when t == typeof(Vector3Int) => _BuildVector3Int(accessor, label),

            _ when t == typeof(Vector2) => _BuildVector2(accessor, label),
            _ when t == typeof(Vector3) => _BuildVector3(accessor, label),
            _ when t == typeof(Vector4) => _BuildVector4(accessor, label),

            _ when t == typeof(int2) => _BuildInt2(accessor, label),
            _ when t == typeof(int3) => _BuildInt3(accessor, label),

            _ when t == typeof(float2) => _BuildFloat2(accessor, label),
            _ when t == typeof(float3) => _BuildFloat3(accessor, label),
            _ when t == typeof(float4) => _BuildFloat4(accessor, label),

            _ when t.IsArray && t.GetArrayRank() == 1 => _BuildArray(accessor, label),
            _ when _IsGenericList(t) => _BuildList(accessor, label),

            _ when typeof(UnityEngine.Object).IsAssignableFrom(t) =>
                _BuildUnityObjectReadout(accessor, label),
            _ when t.IsClass || (t.IsValueType && ! t.IsPrimitive) =>
                _BuildNestedFoldout(accessor, label),

            _ => _BuildUnsupported(accessor, label)
        };

        return result;
    }

    private static bool _IsGenericList(Type t) =>
        t.IsGenericType && typeof(IList).IsAssignableFrom(t) && t.GetGenericArguments().Length == 1;

    // ---------------------------------------------------------------
    // Primitive controls
    // ---------------------------------------------------------------

    private void _OnValueChanged() =>
        onValueChanged?.Invoke();

    private void _RegisterCallbacks<T>(INotifyValueChanged<T> control, MemberAccessor accessor,
                                       Func<T, object> modifier=null) {
        control.RegisterValueChangedCallback(evt => {
            accessor.Set(modifier == null ? evt.newValue : modifier(evt.newValue));
            _OnValueChanged();
        });
    }

    private VisualElement _BuildBool(MemberAccessor accessor, string label) {
        var initial =  accessor.Get<bool>();
        var toggle = new Toggle(label) { value = initial };
        toggle.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(toggle, accessor);
        return toggle;
    }

    private VisualElement _BuildInt(MemberAccessor accessor, string label) {
        int initial = accessor.Get<int>();

        var rangeAttr = accessor.member?.GetCustomAttribute<RangeAttribute>();
        if (rangeAttr != null) {
            var min = (int) rangeAttr.min;
            var max = (int) rangeAttr.max;
            var slider = new SliderInt(label, min, max) { value = initial };
            slider.SetEnabled(accessor.canWrite);
            _RegisterCallbacks(slider, accessor);
            return slider;
        }

        var field = new IntegerField(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor);
        return field;
    }

    private VisualElement _BuildFloat(MemberAccessor accessor, string label) {
        float initial = accessor.Get<float>();

        var rangeAttr = accessor.member?.GetCustomAttribute<RangeAttribute>();
        if (rangeAttr != null) {
            var min = rangeAttr.min;
            var max = rangeAttr.max;
            var slider = new Slider(label, min, max) { value = initial };
            slider.SetEnabled(accessor.canWrite);
            _RegisterCallbacks(slider, accessor);
            return slider;
        }

        var field = new FloatField(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor);
        return field;
    }

    private VisualElement _BuildDouble(MemberAccessor accessor, string label) {
        var initial = accessor.Get<double>();
        var field = new DoubleField(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor);
        return field;
    }

    private VisualElement _BuildString(MemberAccessor accessor, string label) {
        var initial = accessor.Get<string>();
        var field = new TextField(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor);
        return field;
    }

    private VisualElement _BuildEnum(MemberAccessor accessor, string label) {
        var initial = accessor.Get<Enum>();

        // TODO
        // bool isFlags = Attribute.IsDefined(accessor.Type, typeof(FlagsAttribute));
        // if (isFlags)
        // {
        //     var flagsField = new EnumFlagsField(label, initial);
        //     flagsField.SetEnabled(accessor.CanWrite);
        //     flagsField.RegisterValueChangedCallback(evt => accessor.Set(evt.newValue));
        //     return flagsField;
        // }

        var enumField = new EnumField(label, initial);
        enumField.SetEnabled(accessor.canWrite);
        enumField.RegisterValueChangedCallback(evt => accessor.Set(evt.newValue));
        _RegisterCallbacks(enumField, accessor);
        return enumField;
    }

    private VisualElement _BuildVector2Int(MemberAccessor accessor, string label) {
        var initial = accessor.Get<Vector2Int>();
        var field = new Vector2IntField(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor);
        return field;
    }

    private VisualElement _BuildVector3Int(MemberAccessor accessor, string label) {
        var initial = accessor.Get<Vector3Int>();
        var field = new Vector3IntField(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor);
        return field;
    }

    private VisualElement _BuildVector2(MemberAccessor accessor, string label) {
        var initial = accessor.Get<Vector2>();
        var field = new Vector2Field(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor);
        return field;
    }

    private VisualElement _BuildVector3(MemberAccessor accessor, string label) {
        var initial = accessor.Get<Vector3>();
        var field = new Vector3Field(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor);
        return field;
    }

    private VisualElement _BuildVector4(MemberAccessor accessor, string label) {
        var initial = accessor.Get<Vector3>();
        var field = new Vector4Field(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        field.RegisterValueChangedCallback(evt => accessor.Set(evt.newValue));
        _RegisterCallbacks(field, accessor);
        return field;
    }

    private VisualElement _BuildInt2(MemberAccessor accessor, string label) {
        var initialum = accessor.Get<int2>();
        var initial = new Vector2Int(initialum.x, initialum.y);
        var field = new Vector2IntField(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor, vec2 => new int2(vec2.x, vec2.y));
        return field;
    }

    private VisualElement _BuildInt3(MemberAccessor accessor, string label) {
        var initialum = accessor.Get<int3>();
        var initial = new Vector3Int(initialum.x, initialum.y, initialum.z);
        var field = new Vector3IntField(label) { value = initial };

        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor, vec3 => new int3(vec3.x, vec3.y, vec3.z));
        return field;
    }

    private VisualElement _BuildFloat2(MemberAccessor accessor, string label) {
        var initial = (Vector2) accessor.Get<float2>();
        var field = new Vector2Field(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor, vec2 => (float2) vec2);
        return field;
    }

    private VisualElement _BuildFloat3(MemberAccessor accessor, string label) {
        var initial = (Vector3) accessor.Get<float3>();
        var field = new Vector3Field(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor, vec3 => (float3) vec3);
        return field;
    }

    private VisualElement _BuildFloat4(MemberAccessor accessor, string label) {
        var initial = (Vector4) accessor.Get<float4>();
        var field = new Vector4Field(label) { value = initial };
        field.SetEnabled(accessor.canWrite);
        _RegisterCallbacks(field, accessor, vec4 => (float4) vec4);
        return field;
    }

    private VisualElement _BuildColor(MemberAccessor accessor, string label) {
        var initial = accessor.Get<Color>();
        var colorField = new RuntimeColorField(label) { value = initial };
        colorField.SetEnabled(accessor.canWrite);
        colorField.OnValueChanged += (newColor) => {
            accessor.Set(newColor);
            //_OnValueChanged();
        };
        return colorField;
    }
    // ---------------------------------------------------------------
    // Unity.Object references (shown read-only — no runtime object picker exists)
    // ---------------------------------------------------------------

    private VisualElement _BuildUnityObjectReadout(MemberAccessor accessor, string label) {
        var value = accessor.Get<UnityEngine.Object>();
        var initial = value != null ? value.name : "(none)";
        var field = new TextField(label) { value = initial };
        field.SetEnabled(false);
        return field;
    }

    // ---------------------------------------------------------------
    // Nested class/struct -> Foldout
    // ---------------------------------------------------------------

    private VisualElement _BuildNestedFoldout(MemberAccessor accessor, string label) {
        var foldout = new Foldout { text = label, value = false };

        object value = accessor.Get();
        if (value == null) {
            if (accessor.type.IsValueType) {
                value = Activator.CreateInstance(accessor.type);
                accessor.Set(value);
            }
            else if (accessor.type.GetConstructor(Type.EmptyTypes) != null) {
                value = Activator.CreateInstance(accessor.type);
                accessor.Set(value);
            }
            else {
                foldout.Add(new Label("(null — no parameterless constructor available)"));
                return foldout;
            }
        }

        _BuildMembersInto(foldout, accessor, accessor.type);
        return foldout;
    }

    // ---------------------------------------------------------------
    // List<T> -> Foldout + ListView (resizable: add/remove/reorder)
    // ---------------------------------------------------------------

    private VisualElement _BuildList(MemberAccessor accessor, string label) {
        var foldout = new Foldout { text = label, value = false };

        Type listType = accessor.type;
        Type itemType = listType.GetGenericArguments()[0];

        IList currentList = accessor.Get() as IList;
        if (currentList == null) {
            currentList = (IList) Activator.CreateInstance(listType);
            accessor.Set(currentList);
        }

        var listView = new ListView {
            itemsSource = currentList,
            showAddRemoveFooter = true,
            reorderable = true,
            showBorder = true,
            virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
            makeItem = () => new VisualElement(),
            bindItem = (element, index) => {
                element.Clear();
                var itemAccessor = _CreateListItemAccessor(accessor, index, itemType);
                var control = _BuildControlForAccessor(itemAccessor, $"Element {index}");
                element.Add(control);
            }
        };

        foldout.Add(listView);
        return foldout;
    }

    // ---------------------------------------------------------------
    // T[] -> Foldout + ListView (fixed-size: elements editable, but no
    // add/remove/reorder, since arrays don't support Add/Insert/RemoveAt)
    // ---------------------------------------------------------------

    private VisualElement _BuildArray(MemberAccessor accessor, string label) {
        var foldout = new Foldout { text = label, value = false };

        Type arrayType = accessor.type;
        Type itemType = arrayType.GetElementType();

        Array currentArray = accessor.Get() as Array;
        if (currentArray == null) {
            currentArray = Array.CreateInstance(itemType, 0);
            accessor.Set(currentArray);
        }

        var listView = new ListView {
            itemsSource = currentArray,
            showAddRemoveFooter = false, // arrays are fixed-size — Add/Remove isn't supported
            reorderable = false,         // reordering needs Insert/RemoveAt, also unsupported
            showBorder = true,
            virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
            makeItem = () => new VisualElement(),
            bindItem = (element, index) => {
                element.Clear();
                var itemAccessor = _CreateListItemAccessor(accessor, index, itemType);
                var control = _BuildControlForAccessor(itemAccessor, $"Element {index}");
                element.Add(control);
            }
        };

        foldout.Add(listView);
        return foldout;
    }

    private VisualElement _BuildUnsupported(MemberAccessor accessor, string label) {
        // Unsupported type — show a disabled readout rather than silently dropping it.
        var text = new TextField(label) { value = accessor.Get()?.ToString() ?? "(null)" };
        text.SetEnabled(false);
        return text;
    }

    // ---------------------------------------------------------------
    // Name nicification (Unity's ObjectNames.NicifyVariableName is
    // editor-only, so this reimplements the common cases at runtime)
    // ---------------------------------------------------------------

    private static string _Nicify(string name) {
        if (string.IsNullOrEmpty(name)) return name;

        if (name.StartsWith("m_") && name.Length > 2) name = name.Substring(2);
        else if (name.StartsWith("_") && name.Length > 1) name = name.Substring(1);

        if (string.IsNullOrEmpty(name)) return name;

        var sb = new StringBuilder();
        for (int i = 0; i < name.Length; i++) {
            char c = name[i];

            if (i == 0) {
                sb.Append(char.ToUpperInvariant(c));
                continue;
            }

            char prev = name[i - 1];
            bool isUpper = char.IsUpper(c);
            bool prevIsLower = char.IsLower(prev);
            bool prevIsUpper = char.IsUpper(prev);
            bool nextIsLower = i + 1 < name.Length && char.IsLower(name[i + 1]);
            bool isDigit = char.IsDigit(c);
            bool prevIsDigit = char.IsDigit(prev);

            bool insertSpaceForCase = isUpper && (prevIsLower || (prevIsUpper && nextIsLower));
            bool insertSpaceForDigit = isDigit && !prevIsDigit;

            if (insertSpaceForCase || insertSpaceForDigit) sb.Append(' ');
            sb.Append(c);
        }

        return sb.ToString();
    }
}

/// <summary>
/// Minimal runtime replacement for UnityEditor.UIElements.ColorField.
/// Shows a color swatch; clicking it reveals R/G/B/A sliders (0-1) instead of
/// a full HSV picker popup, since no such editor UI is available at runtime.
/// </summary>
public class RuntimeColorField : VisualElement
{
    public event Action<Color> OnValueChanged;

    private readonly VisualElement swatch;
    private readonly VisualElement slidersContainer;
    private readonly Slider rSlider, gSlider, bSlider, aSlider;
    private bool suppressEvents;

    private Color _value;
    public Color value {
        get => _value;
        set {
            _value = value;
            suppressEvents = true;
            _UpdateSwatch();
            _UpdateSliders();
            suppressEvents = false;
        }
    }

    public RuntimeColorField(string label) {
        style.flexDirection = FlexDirection.Column;

        var header = new VisualElement { style = {
                flexDirection = FlexDirection.Row,
                alignItems = Align.Center } };
        var labelElement = new Label(label) { style = {
                minWidth = 120,
                unityTextAlign = TextAnchor.MiddleLeft } };

        swatch = new VisualElement {
            style = {
                width = 44,
                height = 16,
                borderTopLeftRadius = 2,
                borderTopRightRadius = 2,
                borderBottomLeftRadius = 2,
                borderBottomRightRadius = 2,
                borderTopWidth = 1, borderBottomWidth = 1, borderLeftWidth = 1, borderRightWidth = 1,
                borderTopColor = Color.black, borderBottomColor = Color.black,
                borderLeftColor = Color.black, borderRightColor = Color.black
            }
        };
        swatch.RegisterCallback<ClickEvent>(_ => _ToggleSliders());

        header.Add(labelElement);
        header.Add(swatch);
        Add(header);

        slidersContainer = new VisualElement {
            style = {
                display = DisplayStyle.None,
                marginLeft = 130,
                marginTop = 2 }
        };

        rSlider = _MakeChannelSlider("R");
        gSlider = _MakeChannelSlider("G");
        bSlider = _MakeChannelSlider("B");
        aSlider = _MakeChannelSlider("A");
        slidersContainer.Add(rSlider);
        slidersContainer.Add(gSlider);
        slidersContainer.Add(bSlider);
        slidersContainer.Add(aSlider);
        Add(slidersContainer);

        value = Color.white;
    }

    private Slider _MakeChannelSlider(string channelLabel) {
        var slider = new Slider(channelLabel, 0f, 1f);
        slider.RegisterValueChangedCallback(_ => {
            if (suppressEvents) return;
            this._value = new Color(rSlider.value, gSlider.value, bSlider.value, aSlider.value);
            _UpdateSwatch();
            OnValueChanged?.Invoke(this._value);
        });
        return slider;
    }

    private void _ToggleSliders() {
        slidersContainer.style.display =
            slidersContainer.style.display == DisplayStyle.None ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void _UpdateSwatch() => swatch.style.backgroundColor = _value;

    private void _UpdateSliders() {
        rSlider.SetValueWithoutNotify(_value.r);
        gSlider.SetValueWithoutNotify(_value.g);
        bSlider.SetValueWithoutNotify(_value.b);
        aSlider.SetValueWithoutNotify(_value.a);
    }
}

}
