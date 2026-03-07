import './DragWords.css';
import { useState, useEffect } from 'react';
import { getTableData } from '../../services/tableService';
import { getTableDataCropped } from '../../services/tableService';


function useTableData(tablename) {
  const [data, setData] = useState([]);

  useEffect(() => {
    async function fetchData() {
      try {
        const result = await getTableDataCropped({ table: tablename });
        const sort_result = result.data.sort((a, b) => {
          const nameA = (a.Value || "").trim().replace(/^[^a-zA-ZА-Яа-я]+/, "");
          const nameB = (b.Value || "").trim().replace(/^[^a-zA-ZА-Яа-я]+/, "");
          return nameA.localeCompare(nameB, "en");
        });
        setData(sort_result);
      } catch (err) {
        console.error(err);
      }
    }

    fetchData();
  }, [tablename]);

  return data;
}




export default function DragWords({ droppedWords, setDroppedWords, table }) {
  const data = useTableData(table);

  const [words, setWords] = useState([]);

  useEffect(() => {
    setWords(data);
  }, [data]);

  const handleDragStart = (e, word) => {
    e.dataTransfer.setData(
      "application/json",
      JSON.stringify({
        word,
        sourceTable: table
      })
    );
  };

  const handleDrop = (e) => {
    e.preventDefault();

    const data = JSON.parse(
      e.dataTransfer.getData("application/json")
    );

    const word = data.word;
    const sourceTable = data.sourceTable;

    if (sourceTable !== table) return;

    if (!droppedWords.some(w => w.Id === word.Id)) {
      setDroppedWords(prev => [...prev, word]);
      setWords(prev => prev.filter(w => w.Id !== word.Id));
    }
  };

  const handleDragOver = (e) => {
    e.preventDefault();
  };

  return (
    <div className="first-container">
      <div
        className="container"
        onDrop={handleDrop}
        onDragOver={handleDragOver}
      >
        <h3>Drop here</h3>
        {droppedWords.map((word) => (
          <div key={word.Id} className="item">
            {word.Value}
          </div>
        ))}
      </div>
      
      <div className="container">
        <h3>Games</h3>
        {words.map((word) => (
          <div className="item"
            key={word.Id}
            draggable
            onDragStart={(e) => handleDragStart(e, word)}
          >
            {word.Value}
          </div>
        ))}
      </div>
    </div>
  );
}
