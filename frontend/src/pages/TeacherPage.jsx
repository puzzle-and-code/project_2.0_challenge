import { Link } from 'react-router';

export default function TeacherPage() {
  return (
    <>
      <title>Кабинет преподавателя — Вызов</title>
      <h1>Кабинет преподавателя</h1>
      <p className="intro">Здесь появятся материалы для преподавателя.</p>
      <Link className="return-link" to="/login">К выбору кабинета</Link>
    </>
  );
}
