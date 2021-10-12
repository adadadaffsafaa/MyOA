using System.Reflection;


namespace JC.Core.Infrastructure.Reflection
{
    /// <summary>
    /// 定义程序集查找器
    /// </summary>
    public interface IAssemblyFinder : IFinder<Assembly>
    { }
}