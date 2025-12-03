using EnvDTE;

namespace MediatrExtentsion.Package2026.Extensions;

public static class CodeClassExtensions
{
    public static CodeClass InsertInterfaceToTheEnd(this CodeClass codeClass, string interfaceValue)
    {
        if (null == codeClass) throw new ArgumentNullException(nameof(codeClass));

        var editPoint = codeClass.StartPoint.CreateEditPoint();
        editPoint.EndOfLine();
        editPoint.Insert(interfaceValue);
        return codeClass;
    }
}
