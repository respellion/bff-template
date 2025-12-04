import React, { useEffect, useMemo, useState } from "react";
import { Line, XAxis, YAxis, Tooltip, ResponsiveContainer, CartesianGrid, AreaChart, Area } from "recharts";
import { useWeatherForecast } from "../../hooks/api/weather/weather.api.hooks";
import CityTypeahead from "./test.component";

// ——————————————— Types ———————————————
export type DayForecast = {
    datum: string; // ISO date, e.g., "2025-10-17"
    dag: string;   // e.g., "vr"
    icoon: string; // one of the icon keys below
    samenvatting: string;
    tempMin: number;
    tempMax: number;
    neerslagKans: number; // %
    neerslagMm: number;   // mm
    windBft: number;      // Beaufort
    windRichting: string; // N/NO/O/ZO/Z/ZW/W/NW
    zonuren: number;      // hours
    uv: number;           // index
};

// ——————————————— Icons (simple SVGs) ———————————————
const Icon: Record<string, React.FC<React.SVGProps<SVGSVGElement>>> = {
    sun: (p) => (
        <svg viewBox="0 0 24 24" width={24} height={24} {...p}>
            <circle cx="12" cy="12" r="5" fill="currentColor" />
            <g stroke="currentColor" strokeWidth="2" strokeLinecap="round">
                <path d="M12 1v3M12 20v3M4.22 4.22l2.12 2.12M17.66 17.66l2.12 2.12M1 12h3M20 12h3M4.22 19.78l2.12-2.12M17.66 6.34l2.12-2.12" />
            </g>
        </svg>
    ),
    cloud: (p) => (
        <svg viewBox="0 0 24 24" width={24} height={24} {...p}>
            <path d="M7 18h10a4 4 0 1 0-1.2-7.83A6 6 0 0 0 5.06 12" fill="none" stroke="currentColor" strokeWidth="2" />
        </svg>
    ),
    "sun-cloud": (p) => (
        <svg viewBox="0 0 24 24" width={24} height={24} {...p}>
            <circle cx="8" cy="8" r="3" fill="currentColor" />
            <path d="M7 18h10a4 4 0 1 0-1.2-7.83A6 6 0 0 0 5.06 12" fill="none" stroke="currentColor" strokeWidth="2" />
        </svg>
    ),
    rain: (p) => (
        <svg viewBox="0 0 24 24" width={24} height={24} {...p}>
            <path d="M7 16h10a4 4 0 1 0-1.2-7.83A6 6 0 0 0 5.06 10" fill="none" stroke="currentColor" strokeWidth="2" />
            <g stroke="currentColor" strokeWidth="2" strokeLinecap="round">
                <path d="M8 18l-1 3M12 18l-1 3M16 18l-1 3" />
            </g>
        </svg>
    ),
    showers: (p) => (
        <svg viewBox="0 0 24 24" width={24} height={24} {...p}>
            <path d="M7 16h10a4 4 0 1 0-1.2-7.83A6 6 0 0 0 5.06 10" fill="none" stroke="currentColor" strokeWidth="2" />
            <g stroke="currentColor" strokeWidth="2" strokeLinecap="round">
                <path d="M9 18v3M12 18v3M15 18v3" />
            </g>
        </svg>
    ),
};

// ——————————————— Utilities ———————————————
const fmtDay = (iso: string) => new Date(iso).toLocaleDateString("nl-NL", { weekday: "short", day: "2-digit", month: "short" });
const cls = (...xs: (string | false | null | undefined)[]) => xs.filter(Boolean).join(" ");

// ——————————————— Main Component ———————————————
const WeatherForecastDashboard: React.FC = () => {
    const { data, loading, error, fetch } = useWeatherForecast();
    const [plaats, setPlaats] = useState("Pijnacker, Zuid-Holland");
    const [tab, setTab] = useState<"vandaag" | "morgen" | "14">("14");
    const [actief, setActief] = useState<string | null>(data?.[0].date ?? null);

    const chartData = useMemo(() =>
        data?.map(d => ({ datum: d.date, label: new Date(d.date).toLocaleDateString("nl-NL", { weekday: "short" }), min: d.temperature.min, max: d.temperature.max })),
        [data]);
    useEffect(() => { fetch() }, [plaats])

    if (!data || loading) return <span>Loading...</span>
    if (error) return <span>{error}</span>

    const actiefDag = data.find(d => d.date === actief) ?? data[0];

    return (
        <div className="min-h-screen bg-gradient-to-b from-sky-50 to-indigo-50 text-slate-800">
            {/* Top bar */}
            <header className="sticky top-0 z-30 backdrop-blur bg-white/70 border-b border-slate-200">
                <div className="mx-auto max-w-7xl px-4 py-3 flex items-center gap-3">
                    <LocationIcon className="text-sky-600" />
                    <CityTypeahead onChange={setPlaats} value={plaats} />
                    <nav className="ml-auto flex gap-1">
                        <Tab active={tab === "vandaag"} onClick={() => setTab("vandaag")}>Vandaag</Tab>
                        <Tab active={tab === "morgen"} onClick={() => setTab("morgen")}>Morgen</Tab>
                        <Tab active={tab === "14"} onClick={() => setTab("14")}>14 dagen</Tab>
                    </nav>
                </div>
            </header>

            {/* Hero / summary */}
            <section className="mx-auto max-w-7xl px-4 py-6 grid gap-6 md:grid-cols-3">
                <div className="md:col-span-2 rounded-2xl border border-slate-200 bg-white/70 p-5 shadow-sm">
                    <h1 className="text-xl font-semibold">Weer voor <span className="text-sky-700">{plaats}</span></h1>
                    <p className="mt-1 text-slate-600">{actiefDag.summary}</p>

                    <div className="mt-4 grid grid-cols-2 items-end gap-4 sm:grid-cols-4">
                        <Metric label="Max" value={`${actiefDag.temperature.max.toFixed(0)}°`} />
                        <Metric label="Min" value={`${actiefDag.temperature.min.toFixed(0)}°`} />
                        <Metric label="Neerslagkans" value={`${actiefDag.precipation.probabilty}%`} />
                        <Metric label="Wind" value={`${actiefDag.wind.beaufort} Bft ${actiefDag.wind.windDirection}`} />
                    </div>

                    <div className="mt-6 h-40">
                        <ResponsiveContainer width="100%" height="100%">
                            <AreaChart data={chartData} margin={{ top: 10, right: 20, left: 0, bottom: 0 }}>
                                <defs>
                                    <linearGradient id="grad" x1="0" y1="0" x2="0" y2="1">
                                        <stop offset="0%" stopColor="#38bdf8" stopOpacity={0.45} />
                                        <stop offset="100%" stopColor="#6366f1" stopOpacity={0.1} />
                                    </linearGradient>
                                </defs>
                                <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" />
                                <XAxis dataKey="label" tick={{ fontSize: 12 }} />
                                <YAxis hide domain={[Math.min(...data.map(d => d.temperature.min)) - 2, Math.max(...data.map(d => d.temperature.max)) + 2]} />
                                <Tooltip contentStyle={{ borderRadius: 12, borderColor: "#cbd5e1" }} formatter={(v: any, n: any) => [v + "°", n]} />
                                <Area type="monotone" dataKey="max" stroke="#2563eb" fill="url(#grad)" />
                                <Line type="monotone" dataKey="min" stroke="#0ea5e9" dot={{ r: 2 }} />
                            </AreaChart>
                        </ResponsiveContainer>
                    </div>
                </div>

                <div className="rounded-2xl border border-slate-200 bg-white/70 p-5 shadow-sm">
                    <h2 className="font-semibold">Details vandaag</h2>
                    <ul className="mt-3 grid grid-cols-2 gap-3 text-sm">
                        <li className="flex items-center gap-2"><RainIcon className="text-sky-600" /> Neerslag: <span className="ml-auto font-semibold">{actiefDag.precipation.amount.toFixed(1)} mm</span></li>
                        <li className="flex items-center gap-2"><UmbrellaIcon className="text-sky-600" /> Kans: <span className="ml-auto font-semibold">{actiefDag.precipation.probabilty}%</span></li>
                        <li className="flex items-center gap-2"><WindIcon className="text-sky-600" /> Wind: <span className="ml-auto font-semibold">{actiefDag.wind.beaufort} Bft {actiefDag.wind.windDirection}</span></li>
                        <li className="flex items-center gap-2"><SunIcon className="text-amber-500" /> Zonuren: <span className="ml-auto font-semibold">{actiefDag.sun.hours} u</span></li>
                        <li className="flex items-center gap-2"><UvIcon className="text-purple-600" /> UV-index: <span className="ml-auto font-semibold">{actiefDag.sun.uv}</span></li>
                    </ul>
                </div>
            </section>

            {/* 14-day list */}
            <section className="mx-auto max-w-7xl px-4 pb-10">
                <div className="mb-3 flex items-baseline justify-between">
                    <h3 className="text-lg font-semibold">14-daagse verwachting</h3>
                    <span className="text-sm text-slate-500">Klik op een dag voor details</span>
                </div>

                <div className="grid grid-cols-2 gap-2 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-7">
                    {data.map((d) => (
                        <button
                            key={d.date}
                            onClick={() => setActief(d.date)}
                            className={cls(
                                "group rounded-2xl border bg-white/70 p-3 text-left transition shadow-sm",
                                "border-slate-200 hover:border-sky-300 hover:shadow",
                                actief === d.date && "ring-2 ring-sky-400 border-sky-300"
                            )}
                            aria-pressed={actief === d.date}
                        >
                            <div className="flex items-center justify-between gap-3">
                                <div className="text-sm text-slate-500">{fmtDay(d.date)}</div>
                                {React.createElement(Icon['sun'], { className: "text-sky-600" })}
                            </div>
                            <div className="mt-2 text-sm text-slate-600">{d.summary}</div>
                            <div className="mt-3 flex items-center gap-3">
                                <span className="text-xl font-semibold">{d.temperature.max.toFixed(0)}°</span>
                                <span className="text-slate-500">/{d.temperature.min.toFixed(0)}°</span>
                                <span className="ml-auto text-sky-700 text-sm">{d.precipation.probabilty}%</span>
                            </div>
                            <div className="mt-2 flex items-center justify-between text-xs text-slate-500">
                                <span>{d.wind.beaufort} Bft {d.wind.windDirection}</span>
                                <span>{d.precipation.amount.toFixed(1)} mm</span>
                            </div>
                        </button>
                    ))}
                </div>
            </section>

            <footer className="border-t border-slate-200 bg-white/60 py-6 text-center text-sm text-slate-500">
                Respellion 2025
            </footer>
        </div>
    );
};

export default WeatherForecastDashboard;

// ——————————————— UI bits ———————————————
const Tab: React.FC<{ active?: boolean; onClick?: () => void; children: React.ReactNode }> = ({ active, onClick, children }) => (
    <button
        onClick={onClick}
        className={cls(
            "px-3 py-1.5 text-sm rounded-full border transition",
            active ? "bg-sky-600 text-white border-sky-600" : "bg-white/70 text-slate-700 border-slate-300 hover:bg-slate-50"
        )}
        role="tab"
        aria-selected={!!active}
    >{children}</button>
);

const Metric: React.FC<{ label: string; value: string }> = ({ label, value }) => (
    <div className="rounded-xl border border-slate-200 bg-white/60 p-3">
        <div className="text-xs text-slate-500">{label}</div>
        <div className="text-2xl font-semibold">{value}</div>
    </div>
);

// ——————————————— Small Icons ———————————————
const LocationIcon = (p: React.SVGProps<SVGSVGElement>) => (
    <svg viewBox="0 0 24 24" width={20} height={20} {...p}><path fill="currentColor" d="M12 2a7 7 0 0 0-7 7c0 5.25 7 13 7 13s7-7.75 7-13a7 7 0 0 0-7-7zm0 9.5a2.5 2.5 0 1 1 0-5 2.5 2.5 0 0 1 0 5z" /></svg>
);
const RainIcon = (p: React.SVGProps<SVGSVGElement>) => (
    <svg viewBox="0 0 24 24" width={18} height={18} {...p}><path stroke="currentColor" strokeWidth="2" fill="none" d="M7 12h10a4 4 0 1 0-1.2-7.83A6 6 0 0 0 5.06 6" /><path stroke="currentColor" strokeWidth="2" d="M8 16l-1 3M12 16l-1 3M16 16l-1 3" /></svg>
);
const UmbrellaIcon = (p: React.SVGProps<SVGSVGElement>) => (
    <svg viewBox="0 0 24 24" width={18} height={18} {...p}><path d="M12 2a9 9 0 0 0-9 9h18a9 9 0 0 0-9-9Zm0 0v13a3 3 0 0 1-3 3" stroke="currentColor" strokeWidth="2" fill="none" /></svg>
);
const WindIcon = (p: React.SVGProps<SVGSVGElement>) => (
    <svg viewBox="0 0 24 24" width={18} height={18} {...p}><path d="M3 8h10a3 3 0 1 0-3-3M3 12h14a3 3 0 1 1-3 3M3 16h6" stroke="currentColor" strokeWidth="2" fill="none" strokeLinecap="round" /></svg>
);
const SunIcon = (p: React.SVGProps<SVGSVGElement>) => (
    <svg viewBox="0 0 24 24" width={18} height={18} {...p}><circle cx="12" cy="12" r="4" fill="currentColor" /><g stroke="currentColor" strokeWidth="2" strokeLinecap="round"><path d="M12 1v3M12 20v3M4.22 4.22l2.12 2.12M17.66 17.66l2.12 2.12M1 12h3M20 12h3M4.22 19.78l2.12-2.12M17.66 6.34l2.12-2.12" /></g></svg>
);
const UvIcon = (p: React.SVGProps<SVGSVGElement>) => (
    <svg viewBox="0 0 24 24" width={18} height={18} {...p}><path d="M12 3v3M12 18v3M3 12h3M18 12h3M5 5l2 2M17 17l2 2M17 7l2-2M5 19l2-2" stroke="currentColor" strokeWidth="2" /><circle cx="12" cy="12" r="4" fill="currentColor" /></svg>
);
