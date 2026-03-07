import { Link } from "react-router-dom";
import './Header.css'

export default function Header() {
  return (
    <div className="portfolio-header">
        <div className="nav">
            <div className="logo">ADMIN PANEL</div>
            <div className="nav-links">
                <Link to="/" className="nav-link">Home</Link>
                <Link to="/db-control-panel" className="nav-link">DB Control Panel</Link>
                <Link to="/show-tables" className="nav-link">Show Tables</Link>
                <Link to="/form" className="nav-link">Form</Link>
                <Link to="/ownership" className="nav-link">Ownership</Link>
                <Link to="/addpurchase" className="nav-link">AddPurchase</Link>
                <Link to="/attachpurchasetogame" className="nav-link">Attachpurchasetogame</Link>
            </div>
        </div>
    </div>
  );
}