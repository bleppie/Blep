using System.Collections.Generic;
using UnityEngine;

namespace Blep {

    [System.Serializable]
    public abstract class Pool<T> {
        public int numAllocated { get; private set; }
        public int numActive => numAllocated - numFree;
        public int numFree => _stack.Count;

        Stack<T> _stack = new();

        protected abstract T Allocate();

        public T Get()         {
            if (numFree == 0) {
                numAllocated++;
                return Allocate();
            }
            return _stack.Pop();
        }

        public void Release(T element) {
            if (numFree > 0 &&
                ReferenceEquals(_stack.Peek(), element)) {
                Debug.LogError("Trying to destroy object that is already released to pool.");
            }
            _stack.Push(element);
        }

        public override string ToString() {
            return $"Allocated {numAllocated}, Active {numActive}, Free {numFree}";
        }
    }

    public class ObjectPool<T> : Pool<T> where T : new() {
        protected override T Allocate() {
            return new T();
        }
    }

    public class ComponentPool<T> : Pool<T> where T : Component {

        public T template;

        public ComponentPool() {
        }

        public ComponentPool(T t) {
            template = t;
        }

        protected override T Allocate() {
            var obj = Object.Instantiate(template);
            obj.name = template.name + numAllocated.ToString("D3");
            return obj;
        }
    }

    [System.Serializable]
    public class GameObjectPool : Pool<GameObject> {

        public GameObject template;

        protected override GameObject Allocate() {
            var go = Object.Instantiate(template);
            go.name = template.name + numAllocated.ToString("D3");
            return go;
        }

        public void ReleaseChildren(Transform root) {
            foreach (Transform child in root) {
                Release(child.gameObject);
            }
            root.DetachChildren();
        }
    }

}
