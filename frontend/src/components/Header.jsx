import { Link } from 'react-router';

export default function Header({ showUserMenu }) {
  return (
    <header className="header">
      <div className="container header-inner">
        <Link className="brand" to="/login" aria-label="Вызов — выбор кабинета">
          <span className="brand-mark" aria-hidden="true" />
          Вызов
        </Link>
        {showUserMenu && <span className="profile-placeholder">Профиль</span>}
      </div>
    </header>
  );
}
