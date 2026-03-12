import { func } from "../services/backupService";


export default function BackUpButton() {
    async function handleButtonClick() {
        try {
            const blob = await func();
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = url;
            a.download = 'test.txt';
            document.body.appendChild(a);
            a.click();
            a.remove();

            window.URL.revokeObjectURL(url);
        } catch (err) {
            console.error(err);
        }
    }   

    return <button onClick={() => handleButtonClick()}>BackUp Database to txt</button>
}
