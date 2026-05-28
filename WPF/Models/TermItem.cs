// TermItem.cs
// Описание: Презентационная модель (WPF Models) — элемент списка терминов,
//           отображаемый во View. Намеренно отделён от доменной модели
//           HashTableDictionary.DictionaryEntry.


namespace WPF.Models;

public class TermItem
{
    // Термин.
    public string Term { get; set; } = string.Empty;

    // Определение термина.
    public string Definition { get; set; } = string.Empty;

    // Возвращает строковое представление — термин.
    public override string ToString() => Term;
}
