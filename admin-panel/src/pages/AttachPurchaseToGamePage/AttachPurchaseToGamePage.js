import { useState } from "react";
import DragWords from "../../components/DragWords/DragWords";
import { addPurchaseService } from "../../services/addPurchaseService";
import Selector from "../../components/Selector/Selector";
import { AttachPurchaseToGameService } from "../../services/attachPurchaseToGameService";
import './AttachPurchaseToGamePage.css';

export default function AttachPurchaseToGamePage() {
    const [droppedWords1, setDroppedWords1] = useState([]);

    const [value1, setValue1] = useState("");

    const [droppedWords2, setDroppedWords2] = useState([]);

    async function handleButtonClick() {
        try {
            console.log({ type: value1, listofgames: droppedWords1.map(g => g.Id), own: droppedWords2.map(g => g.Id) });
            await AttachPurchaseToGameService({ type: value1, listofgames: droppedWords1.map(g => g.Id), own: droppedWords2.map(g => g.Id) });
        } catch (err) {
            console.error(err);
        }
    }

    console.log("dw", droppedWords1.map(g => g.Id));

    return (
        <div>
            <div className="form">
                <Selector games={ [ {Id: 19, Name: "IS"}, {Id: 20, Name: "A PART OF"} ] } onChange={setValue1}></Selector>

                <div className="form">
                    <div>
                        <DragWords
                            droppedWords={droppedWords1}
                            setDroppedWords={setDroppedWords1}
                            table="listgame"
                        />
                    </div>
                    <div>
                        <DragWords
                            droppedWords={droppedWords2}
                            setDroppedWords={setDroppedWords2}
                            table="own"
                        />
                    </div>
                </div>
                
                <button onClick={() => handleButtonClick()}>Send</button>
            </div>
        </div>
    )
}
