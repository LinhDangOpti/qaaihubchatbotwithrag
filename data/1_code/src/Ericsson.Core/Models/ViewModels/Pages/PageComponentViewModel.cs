using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class PageComponentViewModel<T> : IPageComponentViewModel<T> where T : PublicContentPage
    {
        public PageComponentViewModel(T currentPage)
        {
            CurrentPage = currentPage;
        }

        public T CurrentPage { get; private set; }
    }
    
    public interface IPageComponentViewModel<out T> where T : PublicContentPage
    {
        T CurrentPage { get; }        
    }

}
