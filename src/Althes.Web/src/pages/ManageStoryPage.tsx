import { useEffect, useMemo, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import {
  AlertTriangle,
  ArrowLeft,
  BookmarkCheck,
  Check,
  Clock,
  Copy,
  EyeOff,
  FileText,
  Lock,
  MapPin,
  Pencil,
  Pin,
  Plus,
  RotateCcw,
  Settings,
  ShieldAlert,
  Target,
  Trash2,
  Upload,
  Users,
  Wand2,
} from 'lucide-react';
import { api, getImageUrl } from '../api/client';
import type {
  CastMemberDto,
  CastStatus,
  CharacterDto,
  ConflictDetailDto,
  FactCategory,
  FactDto,
  FactStatus,
  GoalDto,
  GoalLevel,
  GoalStatus,
  Importance,
  LocationDto,
  StoryLocationDto,
  StoryManageDto,
} from '../api/types';
import { Badge, Dialog, EmptyState, getInitials, SwitchField, useToast } from '../components/ui';

type ManageTab = 'config' | 'goals' | 'facts' | 'cast' | 'conflicts' | 'events';
type FactFilter = 'all' | 'public' | 'secret' | 'pinned' | 'inactive';

const GOAL_STATUS_LABELS: Record<GoalStatus, { label: string; tone: 'neutral' | 'aqua' | 'gold' | 'sea' | 'danger' }> =
  {
    Pending: { label: 'Pendiente', tone: 'neutral' },
    Active: { label: 'Activo', tone: 'aqua' },
    Postponed: { label: 'Pospuesto', tone: 'gold' },
    Achieved: { label: 'Cumplido', tone: 'sea' },
    Replaced: { label: 'Reemplazado', tone: 'danger' },
  };

const CAST_STATUS_LABELS: Record<CastStatus, string> = {
  NotIntroduced: 'No introducido',
  Present: 'Presente',
  Absent: 'Ausente',
  Gone: 'Desaparecido / Fuera',
};

const FACT_CATEGORY_LABELS: Record<FactCategory, string> = {
  Trait: 'Rasgo',
  Relationship: 'Relación',
  Possession: 'Posesión',
  Secret: 'Secreto',
  WorldRule: 'Regla del mundo',
  Claim: 'Afirmación',
  State: 'Estado',
};

export function ManageStoryPage() {
  const { storyId } = useParams();
  const navigate = useNavigate();
  const { notify } = useToast();

  const [data, setData] = useState<StoryManageDto | null>(null);
  const [libraryChars, setLibraryChars] = useState<CharacterDto[]>([]);
  const [libraryLocs, setLibraryLocs] = useState<LocationDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [tab, setTab] = useState<ManageTab>('goals');

  // Config form
  const [cfgTitle, setCfgTitle] = useState('');
  const [cfgPremise, setCfgPremise] = useState('');
  const [cfgTone, setCfgTone] = useState('');
  const [cfgLang, setCfgLang] = useState('es');
  const [cfgVisualStyle, setCfgVisualStyle] = useState('');
  const [cfgRules, setCfgRules] = useState('');
  const [cfgLimits, setCfgLimits] = useState('');
  const [savingCfg, setSavingCfg] = useState(false);
  const [resettingStory, setResettingStory] = useState(false);

  // Duplicate dialog
  const [dupDialogOpen, setDupDialogOpen] = useState(false);
  const [dupTitle, setDupTitle] = useState('');
  const [dupPremise, setDupPremise] = useState('');
  const [dupTone, setDupTone] = useState('');
  const [dupLang, setDupLang] = useState('es');
  const [dupVisualStyle, setDupVisualStyle] = useState('');
  const [dupRules, setDupRules] = useState('');
  const [dupLimits, setDupLimits] = useState('');
  const [dupCopyGoals, setDupCopyGoals] = useState(true);
  const [duplicatingStory, setDuplicatingStory] = useState(false);

  // Goal dialog
  const [goalDialogOpen, setGoalDialogOpen] = useState(false);
  const [editingGoal, setEditingGoal] = useState<GoalDto | null>(null);
  const [goalText, setGoalText] = useState('');
  const [goalLevel, setGoalLevel] = useState<GoalLevel>('Story');
  const [goalStatus, setGoalStatus] = useState<GoalStatus>('Active');
  const [goalPostponeReason, setGoalPostponeReason] = useState('');
  const [goalResumeHint, setGoalResumeHint] = useState('');
  const [goalCloseReason, setGoalCloseReason] = useState('');
  const [generatingGoals, setGeneratingGoals] = useState(false);

  // Fact dialog & filter
  const [factFilter, setFactFilter] = useState<FactFilter>('all');
  const [factDialogOpen, setFactDialogOpen] = useState(false);
  const [editingFact, setEditingFact] = useState<FactDto | null>(null);
  const [factText, setFactText] = useState('');
  const [factCategory, setFactCategory] = useState<FactCategory>('State');
  const [factImportance, setFactImportance] = useState<Importance>('Medium');
  const [factPinned, setFactPinned] = useState(false);
  const [factSecret, setFactSecret] = useState(false);
  const [factStatus, setFactStatus] = useState<FactStatus>('Active');

  // Cast dialog
  const [castDialogOpen, setCastDialogOpen] = useState(false);
  const [editingCast, setEditingCast] = useState<CastMemberDto | null>(null);
  const [castSourceLibId, setCastSourceLibId] = useState('');
  const [castName, setCastName] = useState('');
  const [castStatus, setCastStatus] = useState<CastStatus>('NotIntroduced');
  const [castLocationId, setCastLocationId] = useState('');
  const [castDesc, setCastDesc] = useState('');
  const [castPersonality, setCastPersonality] = useState('');
  const [castPreferences, setCastPreferences] = useState('');
  const [castSpeaking, setCastSpeaking] = useState('');
  const [castAppearance, setCastAppearance] = useState('');

  // Story location dialog
  const [locDialogOpen, setLocDialogOpen] = useState(false);
  const [editingLoc, setEditingLoc] = useState<StoryLocationDto | null>(null);
  const [locSourceLibId, setLocSourceLibId] = useState('');
  const [locName, setLocName] = useState('');
  const [locDesc, setLocDesc] = useState('');
  const [locAtm, setLocAtm] = useState('');
  const [locNotable, setLocNotable] = useState('');
  const [locDiscovered, setLocDiscovered] = useState(false);
  const [uploadingLocImage, setUploadingLocImage] = useState(false);

  const load = async () => {
    if (!storyId) return;
    setLoading(true);
    try {
      const [manage, chars, locs] = await Promise.all([
        api.getStoryManage(storyId),
        api.listCharacters(),
        api.listLocations(),
      ]);
      setData(manage);
      setLibraryChars(chars);
      setLibraryLocs(locs);

      setCfgTitle(manage.story.title);
      setCfgPremise(manage.story.premise);
      setCfgTone(manage.story.tone);
      setCfgLang(manage.story.language);
      setCfgVisualStyle(manage.story.visualStyle);
      setCfgRules(manage.story.narratorRules);
      setCfgLimits(manage.story.contentLimits);
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo cargar el inspector de historia.', 'error');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    void load();
  }, [storyId]);

  const filteredFacts = useMemo(() => {
    if (!data) return [];
    return data.facts.filter((f) => {
      if (factFilter === 'public') return !f.isSecret && f.status === 'Active';
      if (factFilter === 'secret') return f.isSecret && f.status === 'Active';
      if (factFilter === 'pinned') return f.isPinned && f.status === 'Active';
      if (factFilter === 'inactive') return f.status !== 'Active';
      return true;
    });
  }, [data, factFilter]);

  if (loading) return <div className="al-card al-card--solid">Cargando inspector de historia...</div>;
  if (!data || !storyId) {
    return (
      <EmptyState
        icon={<ShieldAlert size={38} />}
        title="Historia no encontrada"
        description="Vuelve al listado para seleccionar una historia existente."
        action={
          <Link to="/stories" className="al-btn al-btn--outline">
            Volver a Historias
          </Link>
        }
      />
    );
  }

  const openConflictsCount = data.conflicts.filter((c) => c.conflict.resolutionStatus === 'Open').length;
  const hiddenConflictsCount = data.conflicts.filter(
    (c) => c.conflict.resolutionStatus === 'Open' && c.conflict.isHidden,
  ).length;
  const secretFactsCount = data.facts.filter((f) => f.isSecret && f.status === 'Active').length;

  // ---- Config save ----
  const handleSaveConfig = async () => {
    if (!cfgTitle.trim()) {
      notify('El título es obligatorio.', 'gold');
      return;
    }
    setSavingCfg(true);
    try {
      await api.updateStory(storyId, {
        title: cfgTitle.trim(),
        premise: cfgPremise,
        tone: cfgTone,
        language: cfgLang,
        visualStyle: cfgVisualStyle,
        narratorRules: cfgRules,
        contentLimits: cfgLimits,
      });
      notify('Configuración de la historia guardada.', 'success');
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'Error al guardar configuración.', 'error');
    } finally {
      setSavingCfg(false);
    }
  };

  const handleResetStory = async () => {
    if (
      !window.confirm(
        `¿Reiniciar «${data.story.title}» al capítulo 1?\n\nSe eliminarán todos los capítulos, turnos, hechos, eventos, conflictos y entidades inventadas durante la partida. Se conservarán la premisa, los personajes/lugares iniciales y los objetivos de historia originales.`,
      )
    ) {
      return;
    }
    setResettingStory(true);
    try {
      await api.resetStory(storyId);
      notify(`Historia «${data.story.title}» reiniciada al capítulo 1.`, 'success');
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo reiniciar la historia.', 'error');
    } finally {
      setResettingStory(false);
    }
  };

  const openDuplicateDialog = () => {
    setDupTitle(`${data.story.title} (copia)`);
    setDupPremise(data.story.premise);
    setDupTone(data.story.tone);
    setDupLang(data.story.language);
    setDupVisualStyle(data.story.visualStyle);
    setDupRules(data.story.narratorRules);
    setDupLimits(data.story.contentLimits);
    setDupCopyGoals(true);
    setDupDialogOpen(true);
  };

  const handleDuplicateStory = async () => {
    if (!dupTitle.trim()) {
      notify('El título es obligatorio.', 'gold');
      return;
    }
    setDuplicatingStory(true);
    try {
      const created = await api.duplicateStory(storyId, {
        title: dupTitle.trim(),
        premise: dupPremise,
        tone: dupTone,
        language: dupLang,
        visualStyle: dupVisualStyle,
        narratorRules: dupRules,
        contentLimits: dupLimits,
        copyGoals: dupCopyGoals,
      });
      notify(`Historia duplicada desde cero como «${created.title}».`, 'success');
      setDupDialogOpen(false);
      navigate(`/stories/${created.id}`);
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo duplicar la historia.', 'error');
    } finally {
      setDuplicatingStory(false);
    }
  };

  // ---- Goal handlers ----
  const openCreateGoal = () => {
    setEditingGoal(null);
    setGoalText('');
    setGoalLevel('Story');
    setGoalStatus('Active');
    setGoalPostponeReason('');
    setGoalResumeHint('');
    setGoalCloseReason('');
    setGoalDialogOpen(true);
  };

  const openEditGoal = (g: GoalDto) => {
    setEditingGoal(g);
    setGoalText(g.text);
    setGoalLevel(g.level);
    setGoalStatus(g.status);
    setGoalPostponeReason(g.postponeReason ?? '');
    setGoalResumeHint(g.resumeHint ?? '');
    setGoalCloseReason(g.closeReason ?? '');
    setGoalDialogOpen(true);
  };

  const handleSaveGoal = async () => {
    if (!goalText.trim()) {
      notify('Escribe el texto del objetivo.', 'gold');
      return;
    }
    try {
      if (editingGoal) {
        await api.updateGoal(storyId, editingGoal.id, {
          text: goalText.trim(),
          level: goalLevel,
          status: goalStatus,
          postponeReason: goalPostponeReason || null,
          resumeHint: goalResumeHint || null,
          closeReason: goalCloseReason || null,
        });
        notify('Objetivo actualizado.', 'success');
      } else {
        await api.createGoal(storyId, {
          text: goalText.trim(),
          level: goalLevel,
          status: goalStatus,
        });
        notify('Objetivo creado.', 'success');
      }
      setGoalDialogOpen(false);
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'Error al guardar objetivo.', 'error');
    }
  };

  const handleGenerateMoreGoals = async () => {
    setGeneratingGoals(true);
    try {
      const res = await api.generateStoryGoals(storyId, 3);
      for (const g of res.goals) {
        await api.createGoal(storyId, { level: 'Story', text: g.text, status: 'Pending' });
      }
      notify(`Se añadieron ${res.goals.length} objetivos propuestos como pendientes.`, 'success');
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudieron generar objetivos con IA.', 'gold');
    } finally {
      setGeneratingGoals(false);
    }
  };

  // ---- Fact handlers ----
  const openCreateFact = (secret = false) => {
    setEditingFact(null);
    setFactText('');
    setFactCategory(secret ? 'Secret' : 'State');
    setFactImportance('Medium');
    setFactPinned(false);
    setFactSecret(secret);
    setFactStatus('Active');
    setFactDialogOpen(true);
  };

  const openEditFact = (f: FactDto) => {
    setEditingFact(f);
    setFactText(f.text);
    setFactCategory(f.category);
    setFactImportance(f.importance);
    setFactPinned(f.isPinned);
    setFactSecret(f.isSecret);
    setFactStatus(f.status);
    setFactDialogOpen(true);
  };

  const handleSaveFact = async () => {
    if (!factText.trim()) {
      notify('El texto del hecho es obligatorio.', 'gold');
      return;
    }
    try {
      if (editingFact) {
        await api.updateFact(storyId, editingFact.id, {
          text: factText.trim(),
          category: factCategory,
          importance: factImportance,
          isPinned: factPinned,
          isSecret: factSecret,
          status: factStatus,
        });
        notify('Hecho actualizado (marcado como editado por el usuario).', 'success');
      } else {
        await api.createFact(storyId, {
          text: factText.trim(),
          category: factCategory,
          importance: factImportance,
          isPinned: factPinned,
          isSecret: factSecret,
        });
        notify('Hecho añadido a la memoria de la historia.', 'success');
      }
      setFactDialogOpen(false);
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'Error al guardar el hecho.', 'error');
    }
  };

  const toggleFactPin = async (f: FactDto) => {
    try {
      await api.updateFact(storyId, f.id, {
        text: f.text,
        category: f.category,
        importance: f.importance,
        isPinned: !f.isPinned,
        isSecret: f.isSecret,
        status: f.status,
      });
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo actualizar.', 'error');
    }
  };

  // ---- Cast handlers ----
  const openCreateCast = () => {
    setEditingCast(null);
    setCastSourceLibId('');
    setCastName('');
    setCastStatus('NotIntroduced');
    setCastLocationId('');
    setCastDesc('');
    setCastPersonality('');
    setCastPreferences('');
    setCastSpeaking('');
    setCastAppearance('');
    setCastDialogOpen(true);
  };

  const openEditCast = (m: CastMemberDto) => {
    setEditingCast(m);
    setCastSourceLibId(m.sourceCharacterId ?? '');
    setCastName(m.name);
    setCastStatus(m.status);
    setCastLocationId(m.currentLocationId ?? '');
    setCastDesc(m.shortDescription);
    setCastPersonality(m.personality);
    setCastPreferences(m.preferences);
    setCastSpeaking(m.wayOfSpeaking);
    setCastAppearance(m.physicalAppearance);
    setCastDialogOpen(true);
  };

  const handleSaveCast = async () => {
    try {
      if (editingCast) {
        await api.updateCastMember(storyId, editingCast.id, {
          name: castName.trim(),
          status: castStatus,
          currentLocationId: castLocationId || null,
          shortDescription: castDesc,
          personality: castPersonality,
          preferences: castPreferences,
          wayOfSpeaking: castSpeaking,
          physicalAppearance: castAppearance,
        });
        notify(`«${castName}» actualizado en el reparto.`, 'success');
      } else if (castSourceLibId) {
        await api.addCastMember(storyId, {
          sourceCharacterId: castSourceLibId,
          role: 'Npc',
          status: castStatus,
          currentLocationId: castLocationId || null,
        });
        notify('NPC copiado desde la biblioteca al reparto.', 'success');
      } else {
        if (!castName.trim()) {
          notify('Escribe un nombre o elige un NPC de la biblioteca.', 'gold');
          return;
        }
        await api.addCastMember(storyId, {
          name: castName.trim(),
          role: 'Npc',
          status: castStatus,
          currentLocationId: castLocationId || null,
          shortDescription: castDesc,
          personality: castPersonality,
          preferences: castPreferences,
          wayOfSpeaking: castSpeaking,
          physicalAppearance: castAppearance,
        });
        notify(`«${castName}» añadido solo a esta historia.`, 'success');
      }
      setCastDialogOpen(false);
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'Error al guardar personaje de reparto.', 'error');
    }
  };

  const handlePromoteCast = async (m: CastMemberDto) => {
    try {
      await api.promoteCastToLibrary(storyId, m.id);
      notify(`«${m.name}» guardado también en la biblioteca reutilizable.`, 'success');
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo guardar en biblioteca.', 'error');
    }
  };

  const handleDeleteCast = async (m: CastMemberDto) => {
    if (!window.confirm(`¿Retirar a «${m.name}» del reparto de esta historia?`)) return;
    try {
      await api.deleteCastMember(storyId, m.id);
      notify(`«${m.name}» retirado del reparto.`, 'info');
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo retirar.', 'error');
    }
  };

  // ---- Story Location handlers ----
  const openCreateLoc = () => {
    setEditingLoc(null);
    setLocSourceLibId('');
    setLocName('');
    setLocDesc('');
    setLocAtm('');
    setLocNotable('');
    setLocDiscovered(false);
    setLocDialogOpen(true);
  };

  const openEditLoc = (l: StoryLocationDto) => {
    setEditingLoc(l);
    setLocSourceLibId(l.sourceLocationId ?? '');
    setLocName(l.name);
    setLocDesc(l.description);
    setLocAtm(l.atmosphere);
    setLocNotable(l.notableElements);
    setLocDiscovered(l.discovered);
    setLocDialogOpen(true);
  };

  const handleSaveLoc = async () => {
    try {
      if (editingLoc) {
        await api.updateStoryLocation(storyId, editingLoc.id, {
          name: locName.trim(),
          description: locDesc,
          atmosphere: locAtm,
          notableElements: locNotable,
          discovered: locDiscovered,
        });
        notify(`Lugar «${locName}» actualizado.`, 'success');
      } else if (locSourceLibId) {
        await api.addStoryLocation(storyId, {
          sourceLocationId: locSourceLibId,
          discovered: locDiscovered,
        });
        notify('Localización copiada desde la biblioteca.', 'success');
      } else {
        if (!locName.trim()) {
          notify('Escribe un nombre o elige una localización de la biblioteca.', 'gold');
          return;
        }
        await api.addStoryLocation(storyId, {
          name: locName.trim(),
          description: locDesc,
          atmosphere: locAtm,
          notableElements: locNotable,
          discovered: locDiscovered,
        });
        notify(`Lugar «${locName}» añadido a esta historia.`, 'success');
      }
      setLocDialogOpen(false);
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'Error al guardar localización.', 'error');
    }
  };

  const handleUploadStoryLocImage = async (file: File | undefined) => {
    if (!editingLoc || !file) return;
    setUploadingLocImage(true);
    try {
      const updated = await api.uploadStoryLocationImage(storyId, editingLoc.id, file);
      setEditingLoc(updated);
      notify('Foto de referencia actualizada para esta historia.', 'success');
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo subir la imagen.', 'error');
    } finally {
      setUploadingLocImage(false);
    }
  };

  const handleDeleteStoryLocImage = async () => {
    if (!editingLoc || !editingLoc.referenceImagePath) return;
    try {
      const updated = await api.deleteStoryLocationImage(storyId, editingLoc.id);
      setEditingLoc(updated);
      notify('Foto de referencia eliminada de esta historia.', 'info');
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo eliminar la imagen.', 'error');
    }
  };

  const handleResolveConflict = async (
    item: ConflictDetailDto,
    resolution: 'KeepExisting' | 'AcceptProposed' | 'Dismissed',
  ) => {
    try {
      await api.resolveConflict(storyId, item.conflict.id, { resolution });
      notify(
        resolution === 'AcceptProposed'
          ? 'Conflicto resuelto: hecho anterior reemplazado.'
          : resolution === 'KeepExisting'
            ? 'Conflicto resuelto: se mantiene el hecho actual.'
            : 'Conflicto descartado.',
        'success',
      );
      await load();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo resolver el conflicto.', 'error');
    }
  };

  return (
    <>
      <div className="al-toolbar">
        <Link to={`/stories/${storyId}`} className="al-btn al-btn--ghost al-btn--sm">
          <ArrowLeft size={15} />
          Volver al resumen seguro
        </Link>
        <div className="al-row" style={{ gap: 6 }}>
          <Badge tone="gold">{data.goals.length} objetivos</Badge>
          <Badge tone="danger">{secretFactsCount} secretos activos</Badge>
          {openConflictsCount > 0 && (
            <Badge tone="danger">
              <AlertTriangle size={11} />
              {openConflictsCount} conflictos ({hiddenConflictsCount} ocultos)
            </Badge>
          )}
        </div>
      </div>

      <div className="al-banner">
        <div className="al-banner__left">
          <ShieldAlert size={20} color="var(--gold-600)" />
          <div>
            <div style={{ fontWeight: 600, fontSize: 'var(--text-sm)' }}>
              Gestionar historia: {data.story.title}
            </div>
            <div className="al-field__hint">
              Esta vista muestra información reservada al narrador (objetivos, secretos y conflictos ocultos). Los
              cambios manuales quedan marcados para que el modelo no los sobrescriba sin revisión.
            </div>
          </div>
        </div>
      </div>

      <div className="al-tabs" role="tablist">
        <button type="button" className={`al-tab ${tab === 'goals' ? 'is-active' : ''}`} onClick={() => setTab('goals')}>
          <Target size={14} />
          Objetivos ({data.goals.length})
        </button>
        <button type="button" className={`al-tab ${tab === 'facts' ? 'is-active' : ''}`} onClick={() => setTab('facts')}>
          <Lock size={14} />
          Hechos y secretos ({data.facts.length})
        </button>
        <button type="button" className={`al-tab ${tab === 'cast' ? 'is-active' : ''}`} onClick={() => setTab('cast')}>
          <Users size={14} />
          Reparto y lugares ({data.cast.length + data.locations.length})
        </button>
        <button
          type="button"
          className={`al-tab ${tab === 'conflicts' ? 'is-active' : ''}`}
          onClick={() => setTab('conflicts')}
        >
          <AlertTriangle size={14} />
          Conflictos ({openConflictsCount})
        </button>
        <button
          type="button"
          className={`al-tab ${tab === 'events' ? 'is-active' : ''}`}
          onClick={() => setTab('events')}
        >
          <Clock size={14} />
          Eventos ({data.events.length})
        </button>
        <button
          type="button"
          className={`al-tab ${tab === 'config' ? 'is-active' : ''}`}
          onClick={() => setTab('config')}
        >
          <Settings size={14} />
          Configuración
        </button>
      </div>

      {/* ==========================================
          TAB: GOALS
          ========================================== */}
      {tab === 'goals' && (
        <section className="al-stack">
          <div className="al-toolbar">
            <div>
              <h2 style={{ fontSize: 'var(--text-xl)' }}>Objetivos del narrador</h2>
              <p className="al-field__hint">
                Los objetivos nunca se borran: avanzan a Cumplido, Pospuesto (con pista de regreso) o Reemplazado.
              </p>
            </div>
            <div className="al-row">
              <button
                type="button"
                className="al-btn al-btn--action al-btn--sm"
                onClick={handleGenerateMoreGoals}
                disabled={generatingGoals}
              >
                <Wand2 size={14} />
                {generatingGoals ? 'Generando...' : 'Proponer con IA'}
              </button>
              <button type="button" className="al-btn al-btn--primary al-btn--sm" onClick={openCreateGoal}>
                <Plus size={14} />
                Nuevo objetivo
              </button>
            </div>
          </div>

          {data.goals.length === 0 ? (
            <EmptyState
              icon={<Target size={34} />}
              title="Sin objetivos definidos"
              description="Crea objetivos de historia o capítulo manualmente, o pídele al narrador que proponga algunos a partir de la premisa."
              action={
                <button type="button" className="al-btn al-btn--primary al-btn--sm" onClick={openCreateGoal}>
                  Crear primer objetivo
                </button>
              }
            />
          ) : (
            <div className="al-stack" style={{ gap: 12 }}>
              {data.goals.map((g) => {
                const st = GOAL_STATUS_LABELS[g.status];
                return (
                  <div key={g.id} className="al-card al-card--solid" style={{ padding: '1rem 1.25rem', gap: 8 }}>
                    <div className="al-row" style={{ justifyContent: 'space-between' }}>
                      <div className="al-row" style={{ gap: 6 }}>
                        <Badge tone={st.tone}>{st.label}</Badge>
                        <Badge tone={g.level === 'Story' ? 'azure' : 'neutral'}>
                          {g.level === 'Story' ? 'Arco de historia' : 'Objetivo de capítulo'}
                        </Badge>
                        {g.editedByUser && <Badge tone="gold">Editado por usuario</Badge>}
                      </div>
                      <button type="button" className="al-icon-btn" onClick={() => openEditGoal(g)} title="Editar objetivo">
                        <Pencil size={15} />
                      </button>
                    </div>
                    <p style={{ fontWeight: 600 }}>{g.text}</p>
                    {(g.postponeReason || g.resumeHint) && (
                      <div style={{ fontSize: 'var(--text-xs)', color: 'var(--text-secondary)' }}>
                        {g.postponeReason && <div>Motivo de posposición: {g.postponeReason}</div>}
                        {g.resumeHint && <div>Pista para retomarlo: {g.resumeHint}</div>}
                      </div>
                    )}
                    {g.closeReason && (
                      <div style={{ fontSize: 'var(--text-xs)', color: 'var(--text-secondary)' }}>
                        Motivo de cierre: {g.closeReason}
                      </div>
                    )}
                  </div>
                );
              })}
            </div>
          )}
        </section>
      )}

      {/* ==========================================
          TAB: FACTS & SECRETS
          ========================================== */}
      {tab === 'facts' && (
        <section className="al-stack">
          <div className="al-toolbar">
            <div className="al-tabs">
              {(
                [
                  ['all', `Todos (${data.facts.length})`],
                  ['public', 'Públicos'],
                  ['secret', `Secretos (${secretFactsCount})`],
                  ['pinned', 'Fijados'],
                  ['inactive', 'Reemplazados'],
                ] as [FactFilter, string][]
              ).map(([key, label]) => (
                <button
                  key={key}
                  type="button"
                  className={`al-tab ${factFilter === key ? 'is-active' : ''}`}
                  onClick={() => setFactFilter(key)}
                >
                  {label}
                </button>
              ))}
            </div>
            <div className="al-row">
              <button type="button" className="al-btn al-btn--secondary al-btn--sm" onClick={() => openCreateFact(true)}>
                <EyeOff size={14} />
                Nuevo secreto
              </button>
              <button type="button" className="al-btn al-btn--primary al-btn--sm" onClick={() => openCreateFact(false)}>
                <Plus size={14} />
                Nuevo hecho
              </button>
            </div>
          </div>

          {filteredFacts.length === 0 ? (
            <EmptyState
              icon={<FileText size={34} />}
              title="No hay hechos en este filtro"
              description="Los hechos representan verdades activas de la historia. Los marcados como secreto solo los conoce el narrador."
            />
          ) : (
            <div className="al-stack" style={{ gap: 10 }}>
              {filteredFacts.map((f) => (
                <div key={f.id} className="al-card al-card--solid" style={{ padding: '0.95rem 1.2rem', gap: 8 }}>
                  <div className="al-row" style={{ justifyContent: 'space-between' }}>
                    <div className="al-row" style={{ gap: 6 }}>
                      {f.isSecret && (
                        <Badge tone="danger">
                          <EyeOff size={11} />
                          Secreto
                        </Badge>
                      )}
                      {f.isPinned && (
                        <Badge tone="aqua">
                          <Pin size={11} />
                          Fijado
                        </Badge>
                      )}
                      {!(f.isSecret && f.category === 'Secret') && (
                        <Badge tone="azure">{FACT_CATEGORY_LABELS[f.category]}</Badge>
                      )}
                      <Badge>{f.importance}</Badge>
                      {f.status !== 'Active' && <Badge tone="danger">{f.status}</Badge>}
                      {f.editedByUser && <Badge tone="gold">Usuario</Badge>}
                      {f.sourceChapterNumber > 0 && (
                        <span className="al-field__hint">
                          Cap. {f.sourceChapterNumber}, turno {f.sourceTurnNumber}
                        </span>
                      )}
                    </div>
                    <div className="al-row" style={{ gap: 2 }}>
                      <button
                        type="button"
                        className="al-icon-btn"
                        onClick={() => toggleFactPin(f)}
                        title={f.isPinned ? 'Quitar fijado' : 'Fijar en memoria prioritaria'}
                      >
                        <Pin size={15} color={f.isPinned ? 'var(--accent)' : undefined} />
                      </button>
                      <button type="button" className="al-icon-btn" onClick={() => openEditFact(f)} title="Editar hecho">
                        <Pencil size={15} />
                      </button>
                    </div>
                  </div>
                  <p style={{ opacity: f.status === 'Active' ? 1 : 0.65 }}>{f.text}</p>
                </div>
              ))}
            </div>
          )}
        </section>
      )}

      {/* ==========================================
          TAB: CAST & STORY LOCATIONS
          ========================================== */}
      {tab === 'cast' && (
        <div className="al-grid--two">
          <section className="al-stack">
            <div className="al-toolbar">
              <h2 style={{ fontSize: 'var(--text-xl)' }}>Reparto de la historia ({data.cast.length})</h2>
              <button type="button" className="al-btn al-btn--primary al-btn--sm" onClick={openCreateCast}>
                <Plus size={14} />
                Añadir NPC
              </button>
            </div>
            {data.cast.map((m) => (
              <div key={m.id} className="al-card al-card--solid" style={{ padding: '1rem 1.2rem', gap: 10 }}>
                <div className="al-row" style={{ justifyContent: 'space-between' }}>
                  <div className="al-row">
                    <span className={`al-avatar ${m.role === 'Protagonist' ? 'al-avatar--gold' : ''}`}>
                      {getInitials(m.name)}
                    </span>
                    <div>
                      <div style={{ fontWeight: 600 }}>{m.name}</div>
                      <div className="al-row" style={{ gap: 6, marginTop: 3 }}>
                        <Badge tone={m.role === 'Protagonist' ? 'gold' : 'aqua'}>
                          {m.role === 'Protagonist' ? 'Protagonista' : 'NPC'}
                        </Badge>
                        <Badge>{CAST_STATUS_LABELS[m.status]}</Badge>
                        {!m.sourceCharacterId && <Badge tone="azure">Solo en historia</Badge>}
                      </div>
                    </div>
                  </div>
                  <div className="al-row" style={{ gap: 2 }}>
                    {!m.sourceCharacterId && (
                      <button
                        type="button"
                        className="al-icon-btn"
                        onClick={() => handlePromoteCast(m)}
                        title="Guardar en la biblioteca reutilizable"
                      >
                        <Upload size={15} />
                      </button>
                    )}
                    <button type="button" className="al-icon-btn" onClick={() => openEditCast(m)} title="Editar">
                      <Pencil size={15} />
                    </button>
                    {m.role !== 'Protagonist' && (
                      <button
                        type="button"
                        className="al-icon-btn al-icon-btn--danger"
                        onClick={() => handleDeleteCast(m)}
                        title="Retirar del reparto"
                      >
                        <Trash2 size={15} />
                      </button>
                    )}
                  </div>
                </div>
                {m.shortDescription && <p style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)' }}>{m.shortDescription}</p>}
              </div>
            ))}
          </section>

          <section className="al-stack">
            <div className="al-toolbar">
              <h2 style={{ fontSize: 'var(--text-xl)' }}>Localizaciones ({data.locations.length})</h2>
              <button type="button" className="al-btn al-btn--action al-btn--sm" onClick={openCreateLoc}>
                <Plus size={14} />
                Añadir lugar
              </button>
            </div>
            {data.locations.length === 0 ? (
              <EmptyState
                icon={<MapPin size={30} />}
                title="Sin lugares asignados"
                description="Añade localizaciones desde tu biblioteca o crea lugares exclusivos de esta historia."
              />
            ) : (
              data.locations.map((l) => {
                const locImgUrl = getImageUrl(l.referenceImagePath);
                return (
                <div key={l.id} className="al-card al-card--solid" style={{ padding: '1rem 1.2rem', gap: 8 }}>
                  <div className="al-row" style={{ justifyContent: 'space-between', flexWrap: 'nowrap' }}>
                    <div className="al-row" style={{ gap: 12, flexWrap: 'nowrap' }}>
                      {locImgUrl && (
                        <div className="al-ref-thumb al-ref-thumb--compact">
                          <img src={locImgUrl} alt={l.name} />
                        </div>
                      )}
                      <div>
                        <div style={{ fontWeight: 600 }}>{l.name}</div>
                        <div className="al-row" style={{ gap: 6, marginTop: 4 }}>
                          <Badge tone={l.discovered ? 'sea' : 'neutral'}>
                            {l.discovered ? 'Descubierto' : 'No descubierto'}
                          </Badge>
                          {!l.sourceLocationId && <Badge tone="azure">Solo en historia</Badge>}
                          {l.referenceImagePath && <Badge tone="aqua">Foto ref.</Badge>}
                        </div>
                      </div>
                    </div>
                    <div className="al-row" style={{ gap: 2 }}>
                      {!l.sourceLocationId && (
                        <button
                          type="button"
                          className="al-icon-btn"
                          onClick={async () => {
                            await api.promoteLocationToLibrary(storyId, l.id);
                            notify(`«${l.name}» guardada en la biblioteca.`, 'success');
                            await load();
                          }}
                          title="Guardar en la biblioteca"
                        >
                          <Upload size={15} />
                        </button>
                      )}
                      <button type="button" className="al-icon-btn" onClick={() => openEditLoc(l)} title="Editar">
                        <Pencil size={15} />
                      </button>
                      <button
                        type="button"
                        className="al-icon-btn al-icon-btn--danger"
                        onClick={async () => {
                          if (!window.confirm(`¿Retirar «${l.name}» de esta historia?`)) return;
                          await api.deleteStoryLocation(storyId, l.id);
                          await load();
                        }}
                        title="Retirar"
                      >
                        <Trash2 size={15} />
                      </button>
                    </div>
                  </div>
                  {l.description && <p style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)' }}>{l.description}</p>}
                </div>
                );
              })
            )}
          </section>
        </div>
      )}

      {/* ==========================================
          TAB: CONFLICTS (VISIBLE & HIDDEN)
          ========================================== */}
      {tab === 'conflicts' && (
        <section className="al-stack">
          <div>
            <h2 style={{ fontSize: 'var(--text-xl)' }}>Conflictos de memoria</h2>
            <p className="al-field__hint">
              Los conflictos que afectan a secretos nunca se preguntan al jugador en la revisión de fin de capítulo: se
              marcan aquí como conflictos ocultos.
            </p>
          </div>
          {data.conflicts.length === 0 ? (
            <EmptyState
              icon={<BookmarkCheck size={34} />}
              title="Sin conflictos registrados"
              description="La memoria de esta historia no presenta contradicciones pendientes."
            />
          ) : (
            data.conflicts.map((item) => {
              const c = item.conflict;
              const isOpen = c.resolutionStatus === 'Open';
              return (
                <div key={c.id} className="al-card al-card--solid" style={{ gap: 12 }}>
                  <div className="al-row" style={{ justifyContent: 'space-between' }}>
                    <div className="al-row" style={{ gap: 6 }}>
                      {c.isHidden ? (
                        <Badge tone="danger">
                          <EyeOff size={11} />
                          Conflicto oculto (secreto)
                        </Badge>
                      ) : (
                        <Badge tone="gold">Conflicto visible</Badge>
                      )}
                      <Badge tone={isOpen ? 'danger' : 'sea'}>
                        {isOpen ? 'Abierto' : `Resuelto: ${c.resolutionStatus}`}
                      </Badge>
                    </div>
                  </div>

                  {c.conflictReason && (
                    <div style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)' }}>
                      Motivo: {c.conflictReason}
                    </div>
                  )}

                  <div className="al-conflict-compare">
                    <div className="al-conflict-box">
                      <div className="eyebrow" style={{ marginBottom: 4 }}>
                        HECHO ACTUAL
                      </div>
                      <p style={{ fontSize: 'var(--text-sm)' }}>{item.existingFactText}</p>
                    </div>
                    <div className="al-conflict-box al-conflict-box--proposed">
                      <div className="eyebrow" style={{ marginBottom: 4 }}>
                        PROPUESTA EXTRAÍDA
                      </div>
                      <p style={{ fontSize: 'var(--text-sm)' }}>{c.proposedText}</p>
                    </div>
                  </div>

                  {isOpen && (
                    <div className="al-row" style={{ justifyContent: 'flex-end' }}>
                      <button
                        type="button"
                        className="al-btn al-btn--ghost al-btn--sm"
                        onClick={() => handleResolveConflict(item, 'Dismissed')}
                      >
                        Descartar
                      </button>
                      <button
                        type="button"
                        className="al-btn al-btn--outline al-btn--sm"
                        onClick={() => handleResolveConflict(item, 'KeepExisting')}
                      >
                        Mantener actual
                      </button>
                      <button
                        type="button"
                        className="al-btn al-btn--primary al-btn--sm"
                        onClick={() => handleResolveConflict(item, 'AcceptProposed')}
                      >
                        <Check size={14} />
                        Aceptar y reemplazar hecho
                      </button>
                    </div>
                  )}
                </div>
              );
            })
          )}
        </section>
      )}

      {/* ==========================================
          TAB: EVENTS
          ========================================== */}
      {tab === 'events' && (
        <section className="al-stack">
          <div>
            <h2 style={{ fontSize: 'var(--text-xl)' }}>Cronología de eventos</h2>
            <p className="al-field__hint">
              Los eventos son inmutables y sirven para construir «La historia hasta ahora» sin resumir resúmenes.
            </p>
          </div>
          {data.events.length === 0 ? (
            <EmptyState
              icon={<Clock size={34} />}
              title="Sin eventos registrados todavía"
              description="Los eventos se extraen al cerrar cada capítulo jugado."
            />
          ) : (
            <div className="al-stack" style={{ gap: 10 }}>
              {data.events.map((ev) => (
                <div key={ev.id} className="al-card al-card--solid" style={{ padding: '0.9rem 1.2rem', gap: 6 }}>
                  <div className="al-row" style={{ gap: 6 }}>
                    <Badge tone="aqua">
                      Cap. {ev.sourceChapterNumber}, turno {ev.sourceTurnNumber}
                    </Badge>
                    <Badge>{ev.importance}</Badge>
                    {ev.isSecret && (
                      <Badge tone="danger">
                        <EyeOff size={11} />
                        Evento secreto
                      </Badge>
                    )}
                  </div>
                  <p>{ev.text}</p>
                </div>
              ))}
            </div>
          )}
        </section>
      )}

      {/* ==========================================
          TAB: STORY CONFIG
          ========================================== */}
      {tab === 'config' && (
        <section className="al-card al-card--solid">
          <div className="al-grid--two">
            <div className="al-field">
              <label className="al-field__label">Título</label>
              <input className="al-input" value={cfgTitle} onChange={(e) => setCfgTitle(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Idioma</label>
              <select className="al-select" value={cfgLang} onChange={(e) => setCfgLang(e.target.value)}>
                <option value="es">Español (es)</option>
                <option value="en">Inglés (en)</option>
              </select>
            </div>
          </div>

          <div className="al-field">
            <label className="al-field__label">Premisa</label>
            <textarea className="al-textarea" rows={3} value={cfgPremise} onChange={(e) => setCfgPremise(e.target.value)} />
          </div>

          <div className="al-grid--two">
            <div className="al-field">
              <label className="al-field__label">Tono</label>
              <input className="al-input" value={cfgTone} onChange={(e) => setCfgTone(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Estilo visual (M2)</label>
              <input className="al-input" value={cfgVisualStyle} onChange={(e) => setCfgVisualStyle(e.target.value)} />
            </div>
          </div>

          <div className="al-grid--two">
            <div className="al-field">
              <label className="al-field__label">Reglas del narrador</label>
              <textarea className="al-textarea" rows={3} value={cfgRules} onChange={(e) => setCfgRules(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Límites de contenido</label>
              <textarea className="al-textarea" rows={3} value={cfgLimits} onChange={(e) => setCfgLimits(e.target.value)} />
            </div>
          </div>

          <div className="al-row" style={{ justifyContent: 'flex-end' }}>
            <button type="button" className="al-btn al-btn--primary" onClick={handleSaveConfig} disabled={savingCfg}>
              {savingCfg ? 'Guardando...' : 'Guardar configuración'}
            </button>
          </div>
        </section>
      )}

      {tab === 'config' && (
        <section className="al-card al-card--solid">
          <div>
            <div className="eyebrow">REINICIAR O BIFURCAR PARTIDA</div>
            <h3 className="al-card__title" style={{ marginTop: 4 }}>
              Empezar de nuevo desde el capítulo 1
            </h3>
            <p className="al-field__hint" style={{ marginTop: 4 }}>
              Puedes crear una copia limpia para retocar la premisa sin perder esta partida, o reiniciar esta misma
              historia borrando capítulos, hechos, eventos y entidades inventadas en ejecución.
            </p>
          </div>
          <div className="al-row" style={{ gap: 10, flexWrap: 'wrap' }}>
            <button type="button" className="al-btn al-btn--outline" onClick={openDuplicateDialog}>
              <Copy size={15} />
              Duplicar desde cero
            </button>
            <button
              type="button"
              className="al-btn al-btn--danger"
              onClick={handleResetStory}
              disabled={resettingStory}
            >
              <RotateCcw size={15} />
              {resettingStory ? 'Reiniciando...' : 'Reiniciar historia al capítulo 1'}
            </button>
          </div>
        </section>
      )}

      {/* ==========================================
          DIALOGS
          ========================================== */}
      <Dialog
        open={goalDialogOpen}
        eyebrow="OBJETIVOS DEL NARRADOR"
        title={editingGoal ? 'Editar objetivo' : 'Nuevo objetivo'}
        onClose={() => setGoalDialogOpen(false)}
        footer={
          <>
            <button type="button" className="al-btn al-btn--ghost" onClick={() => setGoalDialogOpen(false)}>
              Cancelar
            </button>
            <button type="button" className="al-btn al-btn--primary" onClick={handleSaveGoal}>
              Guardar objetivo
            </button>
          </>
        }
      >
        <div className="al-field">
          <label className="al-field__label">Descripción del objetivo</label>
          <textarea className="al-textarea" rows={3} value={goalText} onChange={(e) => setGoalText(e.target.value)} />
        </div>
        <div className="al-grid--two">
          <div className="al-field">
            <label className="al-field__label">Nivel</label>
            <select className="al-select" value={goalLevel} onChange={(e) => setGoalLevel(e.target.value as GoalLevel)}>
              <option value="Story">Historia (arco largo)</option>
              <option value="Chapter">Capítulo (paso concreto)</option>
            </select>
          </div>
          <div className="al-field">
            <label className="al-field__label">Estado</label>
            <select
              className="al-select"
              value={goalStatus}
              onChange={(e) => setGoalStatus(e.target.value as GoalStatus)}
            >
              <option value="Pending">Pendiente</option>
              <option value="Active">Activo</option>
              <option value="Postponed">Pospuesto</option>
              <option value="Achieved">Cumplido</option>
              <option value="Replaced">Reemplazado</option>
            </select>
          </div>
        </div>
        {goalStatus === 'Postponed' && (
          <div className="al-grid--two">
            <div className="al-field">
              <label className="al-field__label">Motivo de posposición</label>
              <input className="al-input" value={goalPostponeReason} onChange={(e) => setGoalPostponeReason(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Pista para retomarlo</label>
              <input className="al-input" value={goalResumeHint} onChange={(e) => setGoalResumeHint(e.target.value)} />
            </div>
          </div>
        )}
        {goalStatus === 'Replaced' && (
          <div className="al-field">
            <label className="al-field__label">Motivo de cierre / reemplazo</label>
            <input className="al-input" value={goalCloseReason} onChange={(e) => setGoalCloseReason(e.target.value)} />
          </div>
        )}
      </Dialog>

      <Dialog
        open={factDialogOpen}
        eyebrow="MEMORIA DE LA HISTORIA"
        title={editingFact ? 'Editar hecho' : factSecret ? 'Nuevo secreto del narrador' : 'Nuevo hecho'}
        onClose={() => setFactDialogOpen(false)}
        footer={
          <>
            <button type="button" className="al-btn al-btn--ghost" onClick={() => setFactDialogOpen(false)}>
              Cancelar
            </button>
            <button type="button" className="al-btn al-btn--primary" onClick={handleSaveFact}>
              Guardar hecho
            </button>
          </>
        }
      >
        <div className="al-field">
          <label className="al-field__label">Texto del hecho</label>
          <textarea className="al-textarea" rows={3} value={factText} onChange={(e) => setFactText(e.target.value)} />
        </div>
        <div className="al-grid--two">
          <div className="al-field">
            <label className="al-field__label">Categoría</label>
            <select
              className="al-select"
              value={factCategory}
              onChange={(e) => setFactCategory(e.target.value as FactCategory)}
            >
              {(Object.keys(FACT_CATEGORY_LABELS) as FactCategory[]).map((k) => (
                <option key={k} value={k}>
                  {FACT_CATEGORY_LABELS[k]}
                </option>
              ))}
            </select>
          </div>
          <div className="al-field">
            <label className="al-field__label">Importancia</label>
            <select
              className="al-select"
              value={factImportance}
              onChange={(e) => setFactImportance(e.target.value as Importance)}
            >
              <option value="Low">Baja</option>
              <option value="Medium">Media</option>
              <option value="High">Alta</option>
            </select>
          </div>
        </div>
        {editingFact && (
          <div className="al-field">
            <label className="al-field__label">Estado</label>
            <select
              className="al-select"
              value={factStatus}
              onChange={(e) => setFactStatus(e.target.value as FactStatus)}
            >
              <option value="Active">Activo</option>
              <option value="Replaced">Reemplazado</option>
              <option value="Retracted">Retractado</option>
            </select>
          </div>
        )}
        <SwitchField
          label="Marcar como secreto"
          hint="El narrador lo conoce en su nota privada, pero permanece oculto al protagonista y fuera de las sugerencias."
          checked={factSecret}
          onChange={setFactSecret}
        />
        <SwitchField
          label="Fijar en memoria prioritaria"
          hint="Los hechos fijados se incluyen siempre primero dentro del presupuesto de 4K tokens de hechos."
          checked={factPinned}
          onChange={setFactPinned}
        />
      </Dialog>

      <Dialog
        open={castDialogOpen}
        eyebrow="REPARTO DE LA HISTORIA"
        title={editingCast ? `Editar a ${editingCast.name}` : 'Añadir NPC al reparto'}
        onClose={() => setCastDialogOpen(false)}
        footer={
          <>
            <button type="button" className="al-btn al-btn--ghost" onClick={() => setCastDialogOpen(false)}>
              Cancelar
            </button>
            <button type="button" className="al-btn al-btn--primary" onClick={handleSaveCast}>
              Guardar
            </button>
          </>
        }
      >
        {!editingCast && (
          <div className="al-field">
            <label className="al-field__label">Copiar desde la biblioteca (opcional)</label>
            <select
              className="al-select"
              value={castSourceLibId}
              onChange={(e) => setCastSourceLibId(e.target.value)}
            >
              <option value="">Crear personaje exclusivo de esta historia...</option>
              {libraryChars
                .filter((c) => !c.isProtagonist)
                .map((c) => (
                  <option key={c.id} value={c.id}>
                    {c.name}
                  </option>
                ))}
            </select>
          </div>
        )}

        {(editingCast || !castSourceLibId) && (
          <>
            <div className="al-field">
              <label className="al-field__label">Nombre</label>
              <input className="al-input" value={castName} onChange={(e) => setCastName(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Descripción breve</label>
              <textarea className="al-textarea" rows={2} value={castDesc} onChange={(e) => setCastDesc(e.target.value)} />
            </div>
            <div className="al-grid--two">
              <div className="al-field">
                <label className="al-field__label">Personalidad</label>
                <textarea className="al-textarea" rows={2} value={castPersonality} onChange={(e) => setCastPersonality(e.target.value)} />
              </div>
              <div className="al-field">
                <label className="al-field__label">Apariencia física</label>
                <textarea className="al-textarea" rows={2} value={castAppearance} onChange={(e) => setCastAppearance(e.target.value)} />
              </div>
            </div>
          </>
        )}

        <div className="al-grid--two">
          <div className="al-field">
            <label className="al-field__label">Estado en historia</label>
            <select
              className="al-select"
              value={castStatus}
              onChange={(e) => setCastStatus(e.target.value as CastStatus)}
            >
              {(Object.keys(CAST_STATUS_LABELS) as CastStatus[]).map((s) => (
                <option key={s} value={s}>
                  {CAST_STATUS_LABELS[s]}
                </option>
              ))}
            </select>
          </div>
          <div className="al-field">
            <label className="al-field__label">Ubicación actual</label>
            <select
              className="al-select"
              value={castLocationId}
              onChange={(e) => setCastLocationId(e.target.value)}
            >
              <option value="">Sin ubicación asignada</option>
              {data.locations.map((l) => (
                <option key={l.id} value={l.id}>
                  {l.name}
                </option>
              ))}
            </select>
          </div>
        </div>
      </Dialog>

      <Dialog
        open={locDialogOpen}
        eyebrow="LOCALIZACIONES DE LA HISTORIA"
        title={editingLoc ? `Editar «${editingLoc.name}»` : 'Añadir localización'}
        onClose={() => setLocDialogOpen(false)}
        footer={
          <>
            <button type="button" className="al-btn al-btn--ghost" onClick={() => setLocDialogOpen(false)}>
              Cancelar
            </button>
            <button type="button" className="al-btn al-btn--primary" onClick={handleSaveLoc}>
              Guardar
            </button>
          </>
        }
      >
        {!editingLoc && (
          <div className="al-field">
            <label className="al-field__label">Copiar desde la biblioteca (opcional)</label>
            <select
              className="al-select"
              value={locSourceLibId}
              onChange={(e) => setLocSourceLibId(e.target.value)}
            >
              <option value="">Crear localización exclusiva de esta historia...</option>
              {libraryLocs.map((l) => (
                <option key={l.id} value={l.id}>
                  {l.name}
                </option>
              ))}
            </select>
          </div>
        )}
        {(editingLoc || !locSourceLibId) && (
          <>
            <div className="al-field">
              <label className="al-field__label">Nombre</label>
              <input className="al-input" value={locName} onChange={(e) => setLocName(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Descripción</label>
              <textarea className="al-textarea" rows={2} value={locDesc} onChange={(e) => setLocDesc(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Atmósfera</label>
              <input className="al-input" value={locAtm} onChange={(e) => setLocAtm(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Elementos notables</label>
              <input className="al-input" value={locNotable} onChange={(e) => setLocNotable(e.target.value)} />
            </div>
          </>
        )}
        <SwitchField
          label="Lugar ya descubierto por el protagonista"
          checked={locDiscovered}
          onChange={setLocDiscovered}
        />

        {editingLoc && (
          <>
            <hr className="al-divider" />
            <div className="al-stack" style={{ gap: 8 }}>
              <div>
                <div className="al-field__label">Foto de referencia de esta historia</div>
                <div className="al-field__hint">
                  Aislada en esta historia: cambiarla aquí no modifica la biblioteca reutilizable.
                </div>
              </div>
              <div className="al-ref-preview">
                {getImageUrl(editingLoc.referenceImagePath) ? (
                  <img
                    className="al-ref-preview__img"
                    src={getImageUrl(editingLoc.referenceImagePath)!}
                    alt={editingLoc.name}
                  />
                ) : (
                  <span style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)' }}>
                    Sin foto de referencia asignada.
                  </span>
                )}
                <div className="al-row" style={{ justifyContent: 'space-between' }}>
                  <label className="al-btn al-btn--outline al-btn--sm al-upload-label">
                    <Upload size={14} />
                    {uploadingLocImage
                      ? 'Subiendo...'
                      : editingLoc.referenceImagePath
                        ? 'Reemplazar foto'
                        : 'Subir foto'}
                    <input
                      type="file"
                      accept="image/png,image/jpeg,image/webp"
                      disabled={uploadingLocImage}
                      onChange={(e) => {
                        const file = e.target.files?.[0];
                        e.target.value = '';
                        void handleUploadStoryLocImage(file);
                      }}
                    />
                  </label>
                  {editingLoc.referenceImagePath && (
                    <button
                      type="button"
                      className="al-btn al-btn--ghost al-btn--sm"
                      onClick={handleDeleteStoryLocImage}
                    >
                      <Trash2 size={14} />
                      Quitar foto
                    </button>
                  )}
                </div>
              </div>
            </div>
          </>
        )}
      </Dialog>

      <Dialog
        open={dupDialogOpen}
        wide
        eyebrow="DUPLICAR DESDE CERO"
        title={`Nueva partida a partir de «${data.story.title}»`}
        onClose={() => setDupDialogOpen(false)}
        footer={
          <>
            <button type="button" className="al-btn al-btn--ghost" onClick={() => setDupDialogOpen(false)}>
              Cancelar
            </button>
            <button
              type="button"
              className="al-btn al-btn--primary"
              onClick={handleDuplicateStory}
              disabled={duplicatingStory}
            >
              <Copy size={14} />
              {duplicatingStory ? 'Duplicando...' : 'Crear copia limpia'}
            </button>
          </>
        }
      >
        <div className="al-stack">
          <p className="al-field__hint">
            Crea una nueva historia desde el capítulo 1 copiando los metadatos, el reparto y los lugares iniciales de
            esta historia (sin hechos, eventos ni capítulos jugados).
          </p>
          <div className="al-grid--two">
            <div className="al-field">
              <label className="al-field__label">Título</label>
              <input className="al-input" value={dupTitle} onChange={(e) => setDupTitle(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Idioma</label>
              <select className="al-select" value={dupLang} onChange={(e) => setDupLang(e.target.value)}>
                <option value="es">Español (es)</option>
                <option value="en">Inglés (en)</option>
              </select>
            </div>
          </div>
          <div className="al-field">
            <label className="al-field__label">Premisa</label>
            <textarea
              className="al-textarea"
              rows={3}
              value={dupPremise}
              onChange={(e) => setDupPremise(e.target.value)}
            />
          </div>
          <div className="al-grid--two">
            <div className="al-field">
              <label className="al-field__label">Tono</label>
              <input className="al-input" value={dupTone} onChange={(e) => setDupTone(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Estilo visual (M2)</label>
              <input className="al-input" value={dupVisualStyle} onChange={(e) => setDupVisualStyle(e.target.value)} />
            </div>
          </div>
          <div className="al-grid--two">
            <div className="al-field">
              <label className="al-field__label">Reglas del narrador</label>
              <textarea className="al-textarea" rows={2} value={dupRules} onChange={(e) => setDupRules(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Límites de contenido</label>
              <textarea className="al-textarea" rows={2} value={dupLimits} onChange={(e) => setDupLimits(e.target.value)} />
            </div>
          </div>
          <SwitchField
            label="Copiar objetivos de historia originales"
            hint="Los objetivos de arco definidos por el usuario volverán al estado Activo."
            checked={dupCopyGoals}
            onChange={setDupCopyGoals}
          />
        </div>
      </Dialog>
    </>
  );
}
