using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Models.ViewModels.Blocks
{
    /// <summary>
    /// Defines common characteristics for view models for pages, including properties used by layout files.
    /// </summary>
    /// <remarks>
    /// Views which should handle several page types (T) can use this interface as model type rather than the
    /// concrete PageViewModel class, utilizing the that this interface is covariant.
    /// </remarks>
    public interface IBlockViewModel<out T> where T : SiteBlockData
    {
        T CurrentBlock { get; }
    }

    public class BlockViewModel<T> : IBlockViewModel<T> where T : SiteBlockData
    {
        public BlockViewModel(T currentBlock)
        {
            CurrentBlock = currentBlock;
        }

        public T CurrentBlock { get; }
    }

    public static class BlockViewModel
    {
        /// <summary>
        /// Returns a BlockViewModel of type <typeparam name="T"/>.
        /// </summary>
        /// <remarks>
        /// Convenience method for creating BlockViewModels without having to specify the type as methods can use type inference while constructors cannot.
        /// </remarks>
        public static BlockViewModel<T> Create<T>(T block) where T : SiteBlockData
        {
            return new BlockViewModel<T>(block);
        }
    }
}
