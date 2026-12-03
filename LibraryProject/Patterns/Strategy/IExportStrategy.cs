
namespace LibraryProject.Patterns.Strategy
{
    public interface IExportStrategy
    {
        void Export(object data, string filePath);
    }
}
