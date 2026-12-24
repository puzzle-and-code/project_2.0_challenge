import { Link } from 'react-router';

export default function LoginPage() {
  return (
    <>
      <title>Вход — Вызов</title>
      <h1>Вход на платформу</h1>
      <p className="intro">Выберите кабинет для предварительного просмотра.</p>
      <nav className="role-list" aria-label="Выбор кабинета">
        <Link className="role-link" to="/student">
          Я студент <span aria-hidden="true">→</span>
        </Link>
        <Link className="role-link" to="/teacher">
          Я преподаватель <span aria-hidden="true">→</span>
        </Link>
      </nav>
    </>
  );
}
