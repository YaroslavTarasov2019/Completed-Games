import './Button.css'

export default function Button({ children, OnClick }) {
    return <button onClick={ OnClick }>{ children }</button>
}