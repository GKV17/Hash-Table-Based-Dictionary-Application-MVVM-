// HashTableDictionaryService.cs
// Описание: Модель — основная реализация словаря терминов на базе хеш-таблицы
//           с разрешением коллизий методом цепочек и динамическим расширением.
namespace HashTableDictionary;

public class HashTableDictionaryService : IDictionaryService
{
    private const int InitialSize = 101;

    private const float MaxLoadFactor = 0.75f;

    private DictionaryEntry?[] _buckets;
    private int _size;
    private int _count;

    public int Count => _count;

    public HashTableDictionaryService()
    {
        _size = InitialSize;
        _buckets = new DictionaryEntry?[_size];
    }

    private int Hash(string term)
    {
        uint hash = 5381;

        foreach (char c in term.ToLowerInvariant())
        {
            hash = ((hash << 5) + hash) + c;
        }

        return (int)(hash % (uint)_size);
    }

    private static bool IsPrime(int n)
    {
        if (n <= 1) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;

        for (int i = 3; i * i <= n; i += 2)
        {
            if (n % i == 0) return false;
        }

        return true;
    }


    private static int GetNextPrime(int value)
    {
        int candidate = value;

        while (!IsPrime(candidate))
        {
            candidate++;
        }

        return candidate;
    }

    private void ResizeIfNeeded()
    {
        if ((float)_count / _size < MaxLoadFactor) return;

        int newSize = GetNextPrime(_size * 2);
        var oldBuckets = _buckets;
        int oldSize = _size;

        _buckets = new DictionaryEntry?[newSize];
        _size = newSize;
        _count = 0;

        // Перехеширование всех существующих записей.
        for (int i = 0; i < oldSize; i++)
        {
            var entry = oldBuckets[i];

            while (entry != null)
            {
                AddInternal(entry.Term, entry.Definition);
                entry = entry.Next;
            }
        }
    }


    private void AddInternal(string term, string definition)
    {
        int index = Hash(term);

        // Новый узел вставляется в начало цепочки.
        var newEntry = new DictionaryEntry(term, definition)
        {
            Next = _buckets[index]
        };

        _buckets[index] = newEntry;
        _count++;
    }

    //Публичные методы интерфейса 

    /// <inheritdoc/>
    public bool Add(string term, string definition)
    {
        if (string.IsNullOrWhiteSpace(term)) return false;

        // Запрет дублирующихся терминов.
        if (Find(term) != null) return false;

        ResizeIfNeeded();
        AddInternal(term, definition);
        return true;
    }

    /// <inheritdoc/>
    public string? Find(string term)
    {
        if (string.IsNullOrWhiteSpace(term)) return null;

        int index = Hash(term);
        var entry = _buckets[index];

        while (entry != null)
        {
            if (string.Equals(entry.Term, term, StringComparison.OrdinalIgnoreCase))
            {
                return entry.Definition;
            }

            entry = entry.Next;
        }

        return null;
    }

    /// <inheritdoc/>
    public bool Remove(string term)
    {
        if (string.IsNullOrWhiteSpace(term)) return false;

        int index = Hash(term);
        DictionaryEntry? prev = null;
        var current = _buckets[index];

        while (current != null)
        {
            if (string.Equals(current.Term, term, StringComparison.OrdinalIgnoreCase))
            {
                if (prev == null)
                {
                    _buckets[index] = current.Next;
                }
                else
                {
                    prev.Next = current.Next;
                }

                _count--;
                return true;
            }

            prev = current;
            current = current.Next;
        }

        return false;
    }

    /// <inheritdoc/>
    public bool Rename(string oldTerm, string newTerm)
    {
        if (string.IsNullOrWhiteSpace(oldTerm) || string.IsNullOrWhiteSpace(newTerm)) return false;

        // Новое имя не должно уже существовать в словаре.
        if (Find(newTerm) != null) return false;

        string? definition = Find(oldTerm);

        if (definition == null) return false;

        Remove(oldTerm);
        return Add(newTerm, definition);
    }

    /// <inheritdoc/>
    public bool UpdateDefinition(string term, string newDefinition)
    {
        if (string.IsNullOrWhiteSpace(term)) return false;

        int index = Hash(term);
        var entry = _buckets[index];

        while (entry != null)
        {
            if (string.Equals(entry.Term, term, StringComparison.OrdinalIgnoreCase))
            {
                entry.Definition = newDefinition;
                return true;
            }

            entry = entry.Next;
        }

        return false;
    }

    /// <inheritdoc/>
    public string[] GetAllTermsSorted()
    {
        var list = new List<string>();

        for (int i = 0; i < _size; i++)
        {
            var entry = _buckets[i];

            while (entry != null)
            {
                list.Add(entry.Term);
                entry = entry.Next;
            }
        }

        list.Sort(StringComparer.OrdinalIgnoreCase);
        return list.ToArray();
    }

    /// <inheritdoc/>
    public string GetStatistics()
    {
        int emptyBuckets = 0;
        int maxChainLength = 0;
        int totalCollisions = 0;

        for (int i = 0; i < _size; i++)
        {
            int chainLength = 0;
            var entry = _buckets[i];

            while (entry != null)
            {
                chainLength++;
                entry = entry.Next;
            }

            if (chainLength == 0)
            {
                emptyBuckets++;
            }
            else if (chainLength > 1)
            {
                maxChainLength = Math.Max(maxChainLength, chainLength);
                totalCollisions += chainLength - 1;
            }
        }

        return $"Размер таблицы:       {_size}\n" +
               $"Элементов:            {_count}\n" +
               $"Коэффициент загрузки: {(float)_count / _size:F3}\n" +
               $"Пустых корзин:        {emptyBuckets}\n" +
               $"Коллизий:             {totalCollisions}\n" +
               $"Макс. цепочка:        {maxChainLength}";
    }

    /// <inheritdoc/>
    public void Clear()
    {
        _buckets = new DictionaryEntry?[_size];
        _count = 0;
    }
}
