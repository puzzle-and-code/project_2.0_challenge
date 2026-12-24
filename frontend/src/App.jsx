import { Navigate, Route, Routes } from 'react-router';
import AppLayout from './components/AppLayout';
import LoginPage from './pages/LoginPage';
import StudentPage from './pages/StudentPage';
import TeacherPage from './pages/TeacherPage';

export default function App() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/login" replace />} />
      <Route element={<AppLayout />}>
        <Route path="login" element={<LoginPage />} />
      </Route>
      <Route element={<AppLayout showUserMenu />}>
        <Route path="student" element={<StudentPage />} />
        <Route path="teacher" element={<TeacherPage />} />
      </Route>
    </Routes>
  );
}
