using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;

namespace Blep {

[UxmlElement]
public partial class SettingsEditor : VisualElement {

    private MemberTypes _memberTypes =
        MemberTypes.Field | MemberTypes.Property;
    private BindingFlags _memberFlags =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private AppSettings _target;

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

    public AppSettings target {
        get => _target;
        set {
            _target = value;
            _Rebuild();
        }
    }

    public bool isShowing {
        get => style.display != DisplayStyle.None;
        set => style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void _Rebuild() {
        Clear();
        Add(_BuildHeader());
        Add(_BuildEditor());
    }

    private VisualElement _BuildHeader() {
        var header = new VisualElement { style = {
                flexDirection = FlexDirection.Row
            } };
        header.name = "SettingsEditorHeader";

        var title = new Label("Settings");
        title.style.flexGrow = 1;
        header.Add(title);

        var saveButton = new Button();
        saveButton.text = "Save";
        saveButton.RegisterCallback<ClickEvent>((_) => target.Save());
        header.Add(saveButton);

        return header;
    }

    private VisualElement _BuildEditor() {
        var scrollView = new ScrollView(ScrollViewMode.Vertical);
        scrollView.name = "SettingsEditorScrollView";

        var runtimeEditor = new RuntimeEditor();
        scrollView.Add(runtimeEditor);
        runtimeEditor.memberTypes = memberTypes;
        runtimeEditor.memberFlags = memberFlags;
        runtimeEditor.target = target;
        runtimeEditor.onValueChanged += () => target.Changed();

        return scrollView;
    }
}

}
