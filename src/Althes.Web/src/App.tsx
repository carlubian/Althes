import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { AppShell } from './components/AppShell';
import { ToastProvider } from './components/ui';
import { CharactersPage } from './pages/CharactersPage';
import { HomePage } from './pages/HomePage';
import { LocationsPage } from './pages/LocationsPage';
import { ManageStoryPage } from './pages/ManageStoryPage';
import { PlayChapterPage } from './pages/PlayChapterPage';
import { StoriesPage } from './pages/StoriesPage';
import { StoryOverviewPage } from './pages/StoryOverviewPage';

export function App() {
  return (
    <ToastProvider>
      <BrowserRouter>
        <Routes>
          <Route element={<AppShell />}>
            <Route path="/" element={<HomePage />} />
            <Route path="/library/characters" element={<CharactersPage />} />
            <Route path="/library/locations" element={<LocationsPage />} />
            <Route path="/stories" element={<StoriesPage />} />
            <Route path="/stories/:storyId" element={<StoryOverviewPage />} />
            <Route path="/stories/:storyId/play" element={<PlayChapterPage />} />
            <Route path="/stories/:storyId/manage" element={<ManageStoryPage />} />
            <Route path="*" element={<Navigate to="/" replace />} />
          </Route>
        </Routes>
      </BrowserRouter>
    </ToastProvider>
  );
}
