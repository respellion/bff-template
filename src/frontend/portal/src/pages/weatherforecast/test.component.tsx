import { Combobox, ComboboxInput, ComboboxOption, ComboboxOptions, Transition } from "@headlessui/react";
import { Fragment, useEffect, useState } from "react";
import { useFindCityByName } from "../../hooks/api/location/location.api.hooks";

export default function CityTypeahead(props: { onChange: (query: string) => void, value: string }) {
    const { data, fetch } = useFindCityByName();
    const [value, setValue] = useState(props.value);
    const [selection, setSelection] = useState(value);

    useEffect(() => { fetch(value) }, [value]);
    useEffect(() => { if (selection !== '') setValue(selection) }, [selection])
    useEffect(() => { if (selection !== '') props.onChange(selection) }, [selection])

    return (
        <div className="relative w-64">
            <Combobox value={value} onChange={(v) => setSelection(v ?? "")}>
                <ComboboxInput
                    className="w-full rounded-lg border border-slate-300 px-3 py-2 focus:outline-none focus:ring-2 focus:ring-sky-400"
                    placeholder="Zoek stad..."
                    onChange={(e) => setValue(e.target.value)}
                />

                {/* Overlay dropdown (absolute) so it doesn't push layout */}
                <Transition
                    as={Fragment}
                    leave="transition ease-in duration-100"
                    leaveFrom="opacity-100"
                    leaveTo="opacity-0"
                >
                    <ComboboxOptions
                        className="
              absolute z-50 mt-1 w-full max-h-60 overflow-auto
              rounded-lg border border-slate-200 bg-white shadow-lg
              focus:outline-none
            "
                    >
                        {data?.length === 0 ? (
                            <div className="px-3 py-2 text-sm text-slate-500">Geen resultaten</div>
                        ) : (
                            data?.map((city) => (
                                <ComboboxOption
                                    key={city}
                                    value={city}
                                    className="cursor-pointer px-3 py-2 text-sm hover:bg-sky-50 ui-active:bg-sky-100"
                                >
                                    {city}
                                </ComboboxOption>
                            ))
                        )}
                    </ComboboxOptions>
                </Transition>
            </Combobox>
        </div>
    );
}
