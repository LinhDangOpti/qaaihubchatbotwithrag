using System.Text;

namespace EPiBootstrapArea.Models.Styles
{
    public interface IStyleConfig : IAttributeData, ISelfStyle
    {
        public static void AppendStyle(StringBuilder styles, string name, string value)
        {
            styles.Append($"{name}:{value};");
        }

        public string GetStyleInline();
        public string GetClassStyle();
    }
}
