/*
 * A pool that adds a Component to the given root node when it's 'alive', and
 * moves it to an inactive root node when it's 'dead'. It creates the inactive
 * root node under the same hierarchy as the given root node.
 */
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Can't subclass from ObjectPool because ObjectPool needs methods in its
// constructor, and base(constructor) can't use anything that relies on 'this'
// because 'this' hasn't been created yet!

namespace Blep {
		public class ChildPool<T> : IEnumerable<T>  where T : Component {
				public Transform root { get; private set; }
				private Transform _poolRoot;
				private T _template;

				public System.Action<T> onCreate;
				public System.Action<T> onActivate;
				public System.Action<T> onDeactivate;
				public System.Action onChange;

        private int _createdChildCount = 0;

				public ChildPool(Transform root, T template=null) {
						this.root = root;

						// Make pool root, set inactive
						_poolRoot = new GameObject($"{root.name}Pool").transform;
						_poolRoot.SetParent(root.parent, false);
						_poolRoot.gameObject.SetActive(false);

						_template = template != null ? template : root.GetChild(0).GetComponent<T>();
				}

				~ChildPool() {
						Object.Destroy(_poolRoot);
						_poolRoot = null;
				}

				private T _CreateChild() {
						var newObject = Object.Instantiate<T>(_template, _poolRoot);
						newObject.name = $"{_template.name}.{_createdChildCount++:D3}";
						if (onCreate != null)
								onCreate(newObject);
						return newObject;
				}

        public bool Check() {
            if (_createdChildCount != childCount + freeChildCount) {
                Log.Warning("ChildPool has created more children {_createdChildCount} than are in the pool " +
                            (childCount + freeChildCount));
                return false;
            }
            return true;
        }

        // Children in use
				public int childCount {
						get => root.childCount;
						set {
								value = Mathf.Max(0, value);

								bool isChange = childCount != value;

								// Add more children if needed
								while (childCount < value) {
										Get();
								}

								// Cache extra children, if any
								while (childCount > value) {
										Release(root.GetChild(childCount - 1).GetComponent<T>());
								}

								if (isChange && onChange != null)
										onChange();
						}
				}

				public T Get() {
						var child = freeChildCount > 0
								? _poolRoot.GetChild(0).GetComponent<T>()
								: _CreateChild();
						child.transform.SetParent(root, false);
						if (onActivate != null)
								onActivate(child);
						return child;
				}

				public void Release(T child) {
						child.transform.SetParent(_poolRoot, false);
						if (onDeactivate != null)
								onDeactivate(child);
				}

				public void ReleaseAll() =>
						childCount = 0;

        // Available children
				public int freeChildCount => _poolRoot.childCount;

				public T GetChild(int i) =>
						root.GetChild(i).GetComponent<T>();

				public T GetFreeChild(int i) =>
						_poolRoot.GetChild(i).GetComponent<T>();

				public IEnumerator<T> children =>
						root.Cast<Transform>().Select(c => c.GetComponent<T>()).GetEnumerator();

				public IEnumerator<T> freeChildren =>
						_poolRoot.Cast<Transform>().Select(c => c.GetComponent<T>()).GetEnumerator();

				public IEnumerator<T> GetEnumerator() => children;
				IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
		}
}
