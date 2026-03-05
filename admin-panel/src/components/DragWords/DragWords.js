import './DragWords.css';
import { useState, useEffect } from 'react';
import { getTableData } from '../../services/tableService';


function useTableData(tablename) {
  const [data, setData] = useState([]);

  useEffect(() => {
    async function fetchData() {
      try {
        const result = await getTableData({ table: tablename });
        const sort_result = result.data.sort((a, b) => {
          const nameA = (a.Name || "").trim().replace(/^[^a-zA-ZА-Яа-я]+/, "");
          const nameB = (b.Name || "").trim().replace(/^[^a-zA-ZА-Яа-я]+/, "");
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




export default function DragWords({ droppedWords, setDroppedWords }) {
  const data = useTableData("listgame");

  const [words, setWords] = useState([]);

  useEffect(() => {
    setWords(data);
  }, [data]);

  const handleDragStart = (e, word) => {
    e.dataTransfer.setData(
      "application/json",
      JSON.stringify(word)
    );
  };

  const handleDrop = (e) => {
    e.preventDefault();

    const word = JSON.parse(
      e.dataTransfer.getData("application/json")
    );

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
            {word.Name}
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
            {word.Name}
          </div>
        ))}
      </div>
    </div>
  );
}
