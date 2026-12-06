using System;
using System.Reflection;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Furtardew.EditorTools
{
    /// <summary>
    /// Editor/test-only fluent setter for private [SerializeField] fields, so runtime data classes keep
    /// read-only public APIs. Field names are the serialized names (e.g. "_maxStack").
    /// </summary>
    public static class DataAuthoring
    {
        private const BindingFlags FieldFlags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        public static T Set<T>(this T target, string fieldName, object value) where T : class
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }
            FieldInfo field = FindField(target.GetType(), fieldName);
            if (field == null)
            {
                throw new MissingFieldException(target.GetType().Name, fieldName);
            }
            field.SetValue(target, value);
            if (target is Object unityObject)
            {
                EditorUtility.SetDirty(unityObject);
            }
            return target;
        }

        public static object Get(this object target, string fieldName)
        {
            FieldInfo field = FindField(target.GetType(), fieldName);
            if (field == null)
            {
                throw new MissingFieldException(target.GetType().Name, fieldName);
            }
            return field.GetValue(target);
        }

        private static FieldInfo FindField(Type type, string name)
        {
            for (Type current = type; current != null; current = current.BaseType)
            {
                FieldInfo field = current.GetField(name, FieldFlags);
                if (field != null)
                {
                    return field;
                }
            }
            return null;
        }
    }
}
