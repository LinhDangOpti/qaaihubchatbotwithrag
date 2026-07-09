export default function DataTableHeader({
  title,
  totalRecords,
}: {
  title: string;
  totalRecords: string;
}) {
  return (
    <div className="row mb-4">
      <div className="col-12">
        <h5>{title}</h5>
      </div>
      <div className="col-12">
        <p>
          Total:{" "}
          <span className="badge rounded-pill text-bg-primary">
            {totalRecords}
          </span>
        </p>
      </div>
    </div>
  );
}
