import './Table.css';

export default function Table({data}) {
  const columns = Object.keys(data[0]);
  const header = columns.map(col => <th key={col}>{col}</th>);
  const rows = data.map((row, i) => (
    <tr key={i}>
      {columns.map(col => (
        row[col] == "+" ? <td id="des1" key={col}>{row[col]}</td> : (row[col] == "-" ? <td id="des2" key={col}>{row[col]}</td> : <td id="des3" key={col}>{row[col]}</td>)
      ))}
    </tr>
  ))

  return (
    <>
      <div className="table-wrapper">
        <table >
          <thead>
            <tr>
              { header }
            </tr>
          </thead>
          <tbody>
            { rows }
          </tbody>
        </table>
      </div>
    </>
  );
}
