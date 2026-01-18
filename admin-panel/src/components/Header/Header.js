import { Link } from "react-router-dom";
import './Header.css'

export default function Header() {
  return (
    <div class="portfolio-header">
        <div class="nav">
            <div class="logo">ADMIN PANEL</div>
            <div class="nav-links">
                <Link to="/" class="nav-link">Home</Link>
                <Link to="/db-control-panel" class="nav-link">DB Control Panel</Link>
                <Link to="/show-tables" class="nav-link">Show Tables</Link>
                <Link to="/form" class="nav-link">Form</Link>
                <Link to="/ownership" class="nav-link">Ownership</Link>
            </div>
        </div>
    </div>
  );
}