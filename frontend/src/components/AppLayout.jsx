import { Outlet } from 'react-router';
import Header from './Header';

export default function AppLayout({ showUserMenu = false }) {
  return (
    <>
      <Header showUserMenu={showUserMenu} />
      <main className="container page">
        <Outlet />
      </main>
    </>
  );
}
