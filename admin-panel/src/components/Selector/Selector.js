import { useState } from "react";

export default function Selector({ games, onChange }) {
  const [selected, setSelected] = useState("");

  const handleChange = (e) => {
    const value = Number(e.target.value);
    setSelected(value);
    onChange(value);
  };

  return (
    <select
      value={selected}
      onChange={handleChange}
    >
      <option value="">Choose</option>

      {games.map(game => (
        <option key={game.Id} value={game.Id}>
          {game.Name}
        </option>
      ))}
    </select>
  );
}