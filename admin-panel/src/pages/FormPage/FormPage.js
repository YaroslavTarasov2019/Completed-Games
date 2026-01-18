import { submitNewTableData } from "../../services/tableService";
import { useState } from "react";


export default function FormPage() {
    const [value1, setValue1] = useState("");
    const [value2, setValue2] = useState("");
    const [value3, setValue3] = useState("");

    async function handleButtonClick() {
        try {
            const request = await submitNewTableData({ table: "listgame", value1: value1, value2: value2, value3: value3, value4: "" });
            
        } catch (err) {
            console.error(err);
        }
    }   



    return (
        <div>
            <div class="form">
                <input type="text" value={value1} onChange={e => setValue1(e.target.value)} placeholder="Name"></input>
                <input type="text" value={value2} onChange={e => setValue2(e.target.value)} placeholder="Serie Id"></input>
                <input type="text" value={value3} onChange={e => setValue3(e.target.value)} placeholder="Year"></input>

                <button onClick={() => handleButtonClick()}>Send</button>
            </div>
        </div>
    )
}
