namespace CretNet.Platform.Blazor.Ui.Components;

/// <summary>Inline SVG icon set for the Cn components.</summary>
public enum CnIconKind
{
    Add,
    Archive,
    ArrowDownload,
    ArrowLeft,
    ArrowRight,
    ArrowSync,
    ArrowUndo,
    Bell,
    BookOpen,
    Box,
    Briefcase,
    Calculator,
    CheckCircle,
    Checkmark,
    Clock,
    Coins,
    Copy,
    Delete,
    Dismiss,
    Document,
    DocumentAdd,
    DocumentStack,
    Edit,
    ErrorCircle,
    Folder,
    Home,
    InfoCircle,
    Location,
    Menu,
    PanelLeft,
    People,
    Play,
    Save,
    Search,
    Send,
    Settings,
    Shop,
    Stop,
    Subtract,
    SwapArrows,
    Warning,
    TaskCheck,

    // Distinct object silhouettes for shared navigation and entity surfaces.
    DocumentSpark,
    DocumentTag,
    DocumentFlow,
    ClipboardArrowRight,
    Truck,
    InvoiceArrowRight,
    ClipboardArrowLeft,
    BoxCheck,
    InvoiceArrowLeft,
    Inbox,
    LinkedBlocks,
    BoxLabel,
    Boxes,
    BoxChecklist,
    Wrench,
    FolderPlan,
    TaskBoard,
    CalendarClock,
    Wallet,
    CreditCard,
    Transfer,
    DocumentMatch,
    IdBadge,
    LedgerExport,

    // Overflow trigger for secondary actions (CnActionMenu).
    More,

    // Chain link for linking/unlinking related records.
    Link,

    // A large and a small spark for the assistant. Appended to keep existing values stable.
    Assistant,

    // The assistant panel (S-341): its history, a new conversation, read-only access, a menu
    // chevron and the four view modes, whose accent is the assistant's part. Appended after Assistant.
    History,
    Compose,
    Shield,
    ChevronDown,
    LayoutNarrow,
    LayoutHalf,
    LayoutFull,
    LayoutWindow,

    // The manual (CnHelpLink, the profile menu): a question mark that opens the manual at a
    // section, and signing out. Appended after the assistant panel kinds.
    QuestionCircle,
    SignOut,

    // Hiding amounts (a host's "hide amounts" switch): an eye, and the same eye struck through.
    Eye,
    EyeOff,

    // The parts of a business in a menu (sales, purchase, stock, reports) and three things that had to
    // share an icon: a bank, one person and a conversation. Drawn once, for the soft style; the other
    // styles take the same drawing.
    Bag,
    Cart,
    Warehouse,
    Chart,
    Bank,
    Person,
    Chat,
}
