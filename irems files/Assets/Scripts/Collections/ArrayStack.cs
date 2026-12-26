using Unity.VisualScripting;

public class ArrayStack<T>
{
  // STACK'İN VERİLERİ
    private T[] items;
   
    // STACK'TE KAÇ ELEMAN VAR
    private int count;
    public int Count
    {
      get
        {
            return count;
        }
    }

    // CONSTRUCTOR-STACK OLUŞTURULUNCA İLK ÇALIŞAN KISIM
    public ArrayStack(int capacity)
    {
       if(capacity<1)
        {
            capacity = 1;
        }
        items = new T[capacity];
        count = 0;
    }
       // PUSH- STACK'E YENİ ELEMAN EKLER
    public void Push(T value)
    {
        // Dizi dolduysa kapasiteyi büyüt
        if(count==items.Length)
            {
            Grow();
        }
        // Yeni elemanı sıradaki boş yere koy
        items[count] = value;

        // Eleman sayısını 1 arttır
        count++;
    }

    //TryPop - STACK'TEN SON EKLENEN ELEMANI ÇIKARIR
    public bool TryPop(out T value)
    {
        // Stack boşsa çıkarılacak eleman yok
        if (count == 0)
        {
            value = default;
            return false;
        }
        // Son elemanın indexine gel
        count--;

        // Son elemanı dışarı ver
        value = items[count];

       // Dizideki eski veriyi temizle
        items[count] = default;

        return true;
    }
    // PEEK - son elemanı silmeden gösterir
    public bool Trypeek(out T value)
    {
        if (count == 0)
        {
            value = default;
            return false;
        }
        value = items[count - 1];
        return true;
    }

     // GROW - DİZİ DOLUNCA KAPASİTEYİ 2 KATINA ÇIKARIR
    private void Grow()
    {
        T[] newItems = new T[items.Length * 2];
        
        // Eski elemanları yeni diziye kopyala
        for (int i = 0; i < items.Length; i++)
        {
            newItems[i] = items[i];
        }
        // Artık yeni büyük diziyi kullan
        items = newItems;
    }
}
