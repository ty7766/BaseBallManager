using System;
using System.Collections.Generic;
using System.Reflection;

/// <summary>
/// 설정 클래스의 필드와 특성을 찾는다. 부모 클래스에 선언된 필드까지 본다
/// </summary>
public static class SettingsReflection
{
    private const BindingFlags DeclaredFields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    /// <summary>
    /// 이름으로 필드 하나. 없으면 null
    /// </summary>
    public static FieldInfo FindField(Type type, string fieldName)
    {
        for (Type current = type; current != null; current = current.BaseType)
        {
            FieldInfo field = current.GetField(fieldName, DeclaredFields);

            if (field != null)
                return field;
        }

        return null;
    }

    /// <summary>
    /// 선언 순서대로 모든 인스턴스 필드 (부모 클래스 것이 먼저)
    /// </summary>
    public static List<FieldInfo> GetFields(Type type)
    {
        List<Type> chain = new List<Type>();

        for (Type current = type; current != null && current != typeof(object); current = current.BaseType)
            chain.Insert(0, current);

        List<FieldInfo> fields = new List<FieldInfo>();

        foreach (Type declaring in chain)
            fields.AddRange(declaring.GetFields(DeclaredFields));

        return fields;
    }
}
