import { Link } from 'react-router';

export default function StudentPage() {
  return (
    <>
      <title>Кабинет студента — Вызов</title>
      <h1>Кабинет студента</h1>
      <p className="intro">Здесь появятся задания конкурса.</p>
      <Link className="return-link" to="/login">К выбору кабинета</Link>
    </>
  );
}
