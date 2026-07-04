using UnityEngine;
using UnityEditor;
using System;
using System.Reflection;

public static class ReflectionHelper
{
    // A more robust method for setting fields of any type
    public static void SetValue(object obj, string fieldName, object value)
    {
        if (obj == null)
        {
            Debug.LogError("ReflectionHelper: Target object is null.");
            return;
        }

        Type t = obj.GetType();
        FieldInfo field = t.GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        if (field == null)
        {
            // The field was not found, which is a common occurrence.
            // We can log a warning instead of an error here.
            return;
        }

        // Handle Unity Object references separately
        if (value is UnityEngine.Object && field.FieldType.IsSubclassOf(typeof(UnityEngine.Object)) || field.FieldType == typeof(UnityEngine.Object))
        {
            if (field.FieldType.IsInstanceOfType(value))
            {
                field.SetValue(obj, value);
            }
            else
            {
                Debug.LogError($"ReflectionHelper: Failed to assign object to field '{fieldName}'. Type mismatch. Found: {value.GetType().Name}, Expected: {field.FieldType.Name}");
            }
        }
        else
        {
            // Handle primitive types and strings
            try
            {
                object convertedValue = Convert.ChangeType(value, field.FieldType);
                field.SetValue(obj, convertedValue);
            }
            catch (Exception e)
            {
                Debug.LogError($"ReflectionHelper: Failed to convert and set field '{fieldName}'. Error: {e.Message}");
            }
        }
    }
}
