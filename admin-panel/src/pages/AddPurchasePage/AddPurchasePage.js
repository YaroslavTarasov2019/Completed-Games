import { useState } from "react";
import './AddPurchasePage.css';
import DragWords from "../../components/DragWords/DragWords";
import { addPurchaseService } from "../../services/addPurchaseService";
import Selector from "../../components/Selector/Selector";

export default function FormPage() {
    const [value1, setValue1] = useState("");
    const [value2, setValue2] = useState("");
    const [value3, setValue3] = useState("");
    const [value4, setValue4] = useState("");
    const [value5, setValue5] = useState("");
    const [value6, setValue6] = useState("");

    const [droppedWords, setDroppedWords] = useState([]);

    async function handleButtonClick() {
        try {
            console.log({ name: value1, shop: value2, price: value3, date: value4, player: value5, currency: value6, listofgames: droppedWords.map(g => g.Id) });
            await addPurchaseService({ name: value1, shop: value2, price: value3, date: value4, player: value5, currency: value6, listofgames: droppedWords.map(g => g.Id) });
        } catch (err) {
            console.error(err);
        }
    }

    console.log("dw", droppedWords.map(g => g.Id));

    return (
        <div>
            <div className="form">
                <input type="text" value={value1} onChange={e => setValue1(e.target.value)} placeholder="Name"></input>
                <Selector games={ [ {Id: 5, Name: "Epic"}, {Id: 6, Name: "Steam"}, {Id: 7, Name: "Uplay"}, {Id: 11, Name: "eShop"},  {Id: 13, Name: "Cart"}, ] } onChange={setValue2}></Selector>
                <input type="number" step="0.01" value={value3} onChange={e => setValue3(parseFloat(e.target.value) || 0)} placeholder="Price"></input>
                <input type="text" value={value4} onChange={e => setValue4(e.target.value)} placeholder="Date"></input>
                <Selector games={ [ {Id: 4, Name: "Yaroslav"}, {Id: 3, Name: "Denys"}, ] } onChange={setValue5}></Selector>
                <Selector games={ [ {Id: 16, Name: "EUR"}, {Id: 15, Name: "UAH"}, {Id: 14, Name: "SEK"}, ] } onChange={setValue6}></Selector>
                <button onClick={() => handleButtonClick()}>Send</button>

                <div>
                    <DragWords
                        droppedWords={droppedWords}
                        setDroppedWords={setDroppedWords}
                        table="listgame"
                    />
                </div>
            </div>
        </div>
    )
}
