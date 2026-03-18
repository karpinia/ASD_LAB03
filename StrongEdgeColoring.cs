
namespace ASD
{
    using ASD.Graphs;
    using System.Collections.Generic;

    public class Lab03 : System.MarshalByRefObject
    {
        // Część I
        // Funkcja zwracajaca kwadrat danego grafu.
        // Kwadratem grafu nazywamy graf o takim samym zbiorze wierzchołków jak graf pierwotny, w którym wierzchołki
        // połączone sa krawędzią jeśli w grafie pierwotnym były polączone krawędzia bądź ścieżką złożoną z 2 krawędzi
        // (ale pętli, czyli krawędzi o początku i końcu w tym samym wierzchołku, nie dodajemy!).
        public Graph Square(Graph graph)
        {
            Graph g = new Graph(graph.VertexCount,graph.Representation);
            for (int v = 0; v < graph.VertexCount; v++) {
                foreach (int u in graph.OutNeighbors(v)) {
                    if (v != u)
                    {
                        g.AddEdge(v,u);
                    }
                    foreach (int w in graph.OutNeighbors(u))
                    {
                        if (w != v) {
                            g.AddEdge(v, w);
                         }
                    }
                }

            }
            return g;
        }

        // Część II
        // Funkcja zwracająca Graf krawędziowy danego grafu.
        // Wierzchołki grafu krawędziwego odpowiadają krawędziom grafu pierwotnego, wierzcholki grafu krawędziwego
        // połączone sa krawędzią jeśli w grafie pierwotnym z krawędzi odpowiadającej pierwszemu z nich można przejść
        // na krawędź odpowiadającą drugiemu z nich przez wspólny wierzchołek.

        // Tablicę names tworzymy i wypełniamy według następującej zasady.
        // Każdemu wierzchołkowi grafu krawędziowego odpowiada element tablicy names (o indeksie równym numerowi wierzchołka)
        // zawierający informację z jakiej krawędzi grafu pierwotnego wierzchołek ten powstał.
        // Np.dla wierzchołka powstałego z krawedzi <0,1> do tablicy zapisujemy krotke (0, 1) - przyda się w dalszych etapach
        public Graph LineGraph(Graph graph, out (int x, int y)[] names)
        {
            List<(int u, int v)> edgesList = new List<(int u, int v)>();
            for(int i = 0; i < graph.VertexCount; i++)
            {
                foreach(int j in graph.OutNeighbors(i))
                {
                    if (i < j)
                    {
                        edgesList.Add((i,j));
                    }
                }
            }
            int newVertexConut = edgesList.Count;
            Graph krawedziowy = new Graph(newVertexConut, graph.Representation);
            names = new(int x, int y)[newVertexConut];
            for(int i = 0; i < newVertexConut; i++)
            {
                names[i] = edgesList[i];
            }
            
            for(int i = 0; i < newVertexConut; i++)
            {
                for(int j = i +1; j<newVertexConut; j++)
                {
                    if(names[j].x == names[i].y || names[j].x == names[i].x || names[j].y == names[i].y || names[j].y == names[i].x)
                    {
                        krawedziowy.AddEdge(i,j);
                    }
                }
            }
            return krawedziowy;
        }

        // Część III
        // Funkcja znajdujaca poprawne kolorowanie wierzchołków danego grafu nieskierowanego.
        // Kolorowanie wierzchołków jest poprawne, gdy każde dwa sąsiadujące wierzchołki mają różne kolory
        // Funkcja ma szukać kolorowania według następujacego algorytmu zachłannego:

        // Dla wszystkich wierzchołków v (od 0 do n-1)
        // pokoloruj wierzcholek v kolorem o najmniejszym możliwym numerze(czyli takim, na który nie są pomalowani jego sąsiedzi)
        // Kolory numerujemy począwszy od 0.

        // UWAGA: Podany opis wyznacza kolorowanie jednoznacznie, jakiekolwiek inne kolorowanie, nawet jeśli spełnia formalnie
        // definicję kolorowania poprawnego, na potrzeby tego zadania będzie uznane za błędne.

        // Funkcja zwraca liczbę użytych kolorów (czyli najwyższy numer użytego koloru + 1),
        // a w tablicy colors zapamiętuje kolory poszczególnych wierzchołkow.
        public int VertexColoring(Graph graph, out int[] colors)
        {
            colors = new int[graph.VertexCount];
            for(int i = 0; i< graph.VertexCount; i++)
            {
                colors[i] = -1;
            }
            int maxColor = -1;
            for(int v = 0; v< graph.VertexCount; v++)
            {
                bool[] usedColors = new bool[graph.VertexCount];

                foreach(int u in graph.OutNeighbors(v))
                {
                    if(colors[u] != -1)
                    {
                        usedColors[colors[u]] = true;
                    }

                    int c = 0;
                    while (usedColors[c] == true)
                    {
                        c++;
                    }
                    colors[v] = c;
                    if(c > maxColor)
                    {
                        maxColor = c;
                    }
                }
            }

            return maxColor + 1;
        }

        // Funkcja znajduje silne kolorowanie krawędzi danego grafu.
        // Silne kolorowanie krawędzi grafu jest poprawne gdy każde dwie krawędzie, które są ze sobą sąsiednie
        // (czyli można przejść z jednej na drugą przez wspólny wierzchołek)
        // albo są połączone inną krawędzią(czyli można przejść z jednej na drugą przez ową inną krawędź), mają różne kolory.

        // Należy zwrocić nowy graf, który będzie miał strukturę identyczną jak zadany graf,
        // ale w wagach krawędzi zostaną zapisane przydzielone kolory.

        // Wskazówka - to bardzo proste.Należy wykorzystać wszystkie poprzednie funkcje.
        // Zastanowić się co możemy powiedzieć o kolorowaniu wierzchołków kwadratu grafu krawędziowego?
        // Jak się to ma do silnego kolorowania krawędzi grafu pierwotnego?
        public int StrongEdgeColoring(Graph graph, out Graph<int> coloredGraph)
        {
  
            Graph krawedziowy = LineGraph(graph, out(int x, int y)[] names);
            Graph kwadratowy = Square(krawedziowy);
       
            int kolory = VertexColoring(kwadratowy, out int[] colors);
            coloredGraph = new Graph<int>(graph.VertexCount, graph.Representation);
            for (int i = 0; i < names.Length; i++) {
                int u = names[i].x;
                int v = names[i].y;
                int color = colors[i];

                coloredGraph.AddEdge(u, v, color);
            }
            return kolory;
        }

    }

}
