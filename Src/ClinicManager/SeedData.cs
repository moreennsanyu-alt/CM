using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using ClinicManager.BO;

namespace ClinicManager;

public static class SeedDataExtensions
{
    static T FindOrCreate<T>(this IObjectSpace os, string key, string value, Action<T> init) where T : class
    {
        var item = os.FindObject<T>(new BinaryOperator(key, value), true);
        if (item == null) { item = os.CreateObject<T>(); init(item); }
        return item;
    }

    public static IReadOnlyList<DrugCategory> SeedDrugCategories(this IObjectSpace os) =>
        new[] { "Analgesics", "Antibiotics", "Antimalarials", "Antihypertensives", "Antidiabetics", "Vitamins" }
            .Select(name => os.FindOrCreate<DrugCategory>("Name", name, x => x.Name = name)).ToList();

    public static IReadOnlyList<InventoryType> SeedInventoryTypes(this IObjectSpace os) =>
        new[] { "Pharmaceutical", "Consumable", "Laboratory Reagent", "Equipment" }
            .Select(name => os.FindOrCreate<InventoryType>("Name", name, x => x.Name = name)).ToList();

    public static IReadOnlyList<Department> SeedDepartments(this IObjectSpace os) =>
        new[] { "General Medicine", "Paediatrics", "Laboratory", "Pharmacy", "Dental", "Administration" }
            .Select(name => os.FindOrCreate<Department>("Name", name, x => x.Name = name)).ToList();

    public static IReadOnlyList<TreatmentType> SeedTreatmentTypes(this IObjectSpace os) =>
        new[] { "Wound Dressing", "Injection", "IV Therapy", "Physiotherapy", "Nebulisation" }
            .Select(name => os.FindOrCreate<TreatmentType>("Name", name, x => x.Name = name)).ToList();

    public static IReadOnlyList<Supplier> SeedSuppliers(this IObjectSpace os) =>
        new[] { "Default Supplier" }
            .Select(name => os.FindOrCreate<Supplier>("Name", name, x => x.Name = name)).ToList();

    public static IReadOnlyList<LabTest> SeedLabTests(this IObjectSpace os) =>
        new[] { ("FBC", "Full Blood Count"), ("MRDT", "Malaria Rapid Test"), ("RBS", "Random Blood Sugar"), ("URI", "Urinalysis") }
            .Select(t => os.FindOrCreate<LabTest>("Code", t.Item1, x => { x.Code = t.Item1; x.Name = t.Item2; })).ToList();

    public static IReadOnlyList<Drug> SeedDrugs(this IObjectSpace os)
    {
        var categories = os.SeedDrugCategories().ToDictionary(c => c.Name);
        var pharma = os.SeedInventoryTypes().First(t => t.Name == "Pharmaceutical");
        return new[]
        {
            ("PCM500", "Paracetamol", "500 mg", "Analgesics"),
            ("IBU400", "Ibuprofen", "400 mg", "Analgesics"),
            ("AMX500", "Amoxicillin", "500 mg", "Antibiotics"),
            ("AL20120", "Artemether/Lumefantrine", "20/120 mg", "Antimalarials"),
            ("AML5", "Amlodipine", "5 mg", "Antihypertensives"),
            ("MET500", "Metformin", "500 mg", "Antidiabetics")
        }.Select(d => os.FindOrCreate<Drug>("Code", d.Item1, x =>
        {
            x.Code = d.Item1; x.Name = d.Item2; x.Strength = d.Item3; x.Form = "Tablet";
            x.Category = categories[d.Item4]; x.InventoryType = pharma;
        })).ToList();
    }

    // Call from your module's Updater.UpdateDatabaseAfterUpdateSchema.
    public static void SeedAll(this IObjectSpace os)
    {
        os.SeedDepartments(); os.SeedTreatmentTypes(); os.SeedSuppliers();
        os.SeedLabTests(); os.SeedDrugs();
        os.CommitChanges();
    }
}
