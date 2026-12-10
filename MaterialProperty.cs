/*
 * MaterialProperty, references a material property allowing you to set, get,
 * store, restore, and animate the property.
 */

using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

namespace Blep {

    public abstract class MaterialProperty {
        public readonly Material material;
        public readonly ShaderId id;

        public MaterialProperty(Material material, string name) {
						this.material = material;
            this.id = name;
            Store();
        }

        public abstract void Store();
        public abstract void Restore();
        public abstract Tween DORestore(float duration);
    }

    public abstract class MaterialProperty<T> : MaterialProperty {

        public T storedValue { get; private set; }
        public T value {
						get => Get();
						set => Set(value);
				}
        public MaterialProperty(Material material, string name) : base(material, name) {}

        // Subclasses must override these
				public abstract T Get();
				public abstract void Set(T value);
				public abstract Tween DO(T to, float duration);

        public override void Store  () => storedValue = value;
        public override void Restore() => Set(storedValue);
        public override Tween DORestore(float duration) => DO(storedValue, duration);

        static public implicit operator T(MaterialProperty<T> prop) => prop.Get();
		}

		public class MaterialFloatProperty : MaterialProperty<float> {
        public MaterialFloatProperty(Material material, string name) : base(material, name) {}
				public override float Get()               => material.GetFloat(id);
				public override void  Set(float value)    => material.SetFloat(id, value);
				public override Tween DO(float to, float duration) => material.DOFloat(to, id, duration);
		}

		public class MaterialVectorProperty : MaterialProperty<Vector4> {
        public MaterialVectorProperty(Material material, string name) : base(material, name) {}
				public override Vector4 Get()               => material.GetVector(id);
				public override void    Set(Vector4 value)  => material.SetVector(id, value);
				public override Tween DO(Vector4 to, float duration) => material.DOVector(to, id, duration);
		}

		public class MaterialColorProperty : MaterialProperty<Color> {
        public MaterialColorProperty(Material material, string name) : base(material, name) {}
				public override Color Get()               => material.GetColor(id);
				public override void  Set(Color value)    => material.SetColor(id, value);
				public override Tween DO(Color to, float duration) => material.DOColor(to, id, duration);
				public Tween DOFade(float to, float duration) => material.DOFade(to, id, duration);
		}

    public class MaterialPropertyCache {

        public List<MaterialProperty> cache { get; set;} = new();

        public void Restore() {
            foreach (var item in cache) {
                item.Restore();
            }
        }

        public Tween DORestore(float duration) {
            var seq = DOTween.Sequence();
            foreach (var item in cache) {
                seq.Join(item.DORestore(duration));
            }
            return seq;
        }
    }


    // Extension methods for Material
    public static class MaterialPropertyX {

        public static MaterialFloatProperty GetFloatProperty(this Material material, string name) =>
 						new (material, name);

        public static MaterialVectorProperty GetVectorProperty(this Material material, string name) =>
 						new (material, name);

        public static MaterialColorProperty GetColorProperty(this Material material, string name) =>
 						new (material, name);
		}

}
