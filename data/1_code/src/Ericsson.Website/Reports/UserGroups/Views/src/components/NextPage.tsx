export function NextPage({
  handleNextPageClick,
  handlePreviousPageClick,
  haveNextPage,
  havePreviousPage,
}: {
  handleNextPageClick: () => void;
  handlePreviousPageClick: () => void;
  haveNextPage: boolean;
  havePreviousPage: boolean;
}) {
  return (
    <>
      {havePreviousPage == true && (
        <button
          type="button"
          className="btn btn-primary me-3"
          onClick={handlePreviousPageClick}
        >
          Previous
        </button>
      )}
      {haveNextPage == true && (
        <button
          type="button"
          className="btn btn-primary"
          onClick={handleNextPageClick}
        >
          Next
        </button>
      )}
    </>
  );
}
