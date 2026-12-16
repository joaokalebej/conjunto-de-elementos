namespace ConjuntoDeElementos;

 public class Network
 {
     private readonly int size;
     private readonly List<HashSet<int>> links;

     
     public Network(int size)
     {
         if(size <= 0)
             throw new ArgumentOutOfRangeException("O tamanho deve ser maior que 0");

         this.size = size;
         links = new List<HashSet<int>>(size + 1);
         
         for(int i = 0; i <= size; i++)
             links.Add(new HashSet<int>());
     }

     public void Connect(int a, int b)
     {
         if (links[a].Contains(b))
             throw new ArgumentException($"{a} e {b} já estão conectados");
         
         links[a].Add(b);
         links[b].Add(a);
     }

     public void Disconnect(int a, int b)
     {
         if (!links[a].Contains(b))
             throw new InvalidOperationException($"{a} e {b} não estão conectados diretamente");
         
         links[a].Remove(b);
         links[b].Remove(a);
     }

     public int LevelConnection(int a, int b)
     {
         var dist = new int[size + 1];
         var visited = new bool[size + 1];
         var queue = new Queue<int>();
         
         queue.Enqueue(a);
         visited[a] = true;

         while (queue.Count > 0)
         {
             int current = queue.Dequeue();

             foreach (int next in links[current])
             {
                 if (visited[next])
                     continue;
                 
                 dist[next] = dist[current] + 1;

                 if (next == b)
                     return dist[next];
                 
                 visited[next] = true;
                 queue.Enqueue(next);
             }
         }
         return 0;
     } 

     private void Validate(int a, int b)
     {
         if (a < 1 || a > size || b < 1 || b > size)
            throw new ArgumentOutOfRangeException($"os elementos devem estar entre 1 e {size}");

         if (a == b)
             throw new ArgumentException("Os elementos devem ser diferentes");
     }
     
 }