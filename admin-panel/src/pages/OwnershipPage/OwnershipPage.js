import { useState, useEffect } from 'react';
import { getOwnershipData } from '../../services/tableService';
import Table from '../../components/Table/Table';


function useTableData(userId) {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    async function fetchData() {
      setLoading(true);
      try {
        const result = await getOwnershipData({ user: userId });
        setData(result.data);
      } catch (err) {
        setError(err);
      } finally {
        setLoading(false);
      }
    }

    fetchData();
  }, [userId]);

  return { data, loading, error };
}

export default function OwnershipPage () {
    const { data, loading, error } = useTableData(4);

    if (loading) return <p>Loading...</p>;
    if (error) return <p>Error</p>;
    if (!data.length) return <p>No data</p>;
    
    return (
        <>
            <p>Yaroslav</p>
            <Table data={ data } ></Table>
        </>
    )
}
