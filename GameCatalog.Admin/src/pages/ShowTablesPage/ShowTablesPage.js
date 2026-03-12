import { useState, useEffect } from 'react';
import { getTableData, submitNewTableData } from '../../services/tableService';
import Button from '../../components/Button/Button';
import { tables } from '../../data/tables';
import Table from '../../components/Table/Table';


function useTableData(tablename) {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    async function fetchData() {
      setLoading(true);
      try {
        const result = await getTableData({ table: tablename });
        setData(result.data);
      } catch (err) {
        setError(err);
      } finally {
        setLoading(false);
      }
    }

    fetchData();
  }, [tablename]);

  return { data, loading, error };
}

export default function ShowTablePage() {
    const [tablename, setTablename] = useState("listgame");
    const { data, loading, error } = useTableData(tablename);

    if (loading) return <p>Loading...</p>;
    if (error) return <p>Error</p>;
    if (!data.length) return <p>No data</p>;
    
    function handleButtonClick(label) {
        setTablename(label);
    }

    const buttons = tables.map(table => <Button key={table.id} OnClick={() => handleButtonClick(table.id)}>{ table.label }</Button>)
    
    return (
        <>
            { buttons }
            <Table data={ data } ></Table>
        </>
    )
}
