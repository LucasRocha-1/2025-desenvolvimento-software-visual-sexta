// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

int valor = 100;
int[] vetor = new int[valor];
Random random = new Random();
for (int i = 0; i < valor; i++)
{
    vetor[i] = random.Next(100);
}

for (int i = 0; i < valor; i++)
{
    Console.WriteLine("Valores: " + vetor[i]);
}

    //ordenaro vetor com uma função da linguagem
    Array.Sort(vetor); 


    for (int i = 0; i < valor; i++)
    {
        Console.WriteLine("Valores: " + vetor[i]);
    }


// 1 - criar vetor
// 2 - percorrer ele
// 3 - prencher ele com valores aleatórios
// 4 - imprimir os valores