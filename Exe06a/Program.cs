// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

int valor = 100;
int[] vetor = new int[valor];
int atual, prox;
Random random = new Random();
for (int i = 0; i < valor; i++)
{
    vetor[i] = random.Next(100);
}

for (int i = 0; i < valor; i++)
{
    Console.WriteLine("Valores: " + vetor[i]);
}

Boolean parar = false;
int check_trocas = 0; 
int check_loops = 0;
while (!parar)
{
    for (int i = 0; i < valor - 1; i++)
    {
        atual = vetor[i];
        prox = vetor[i + 1];
        if (atual > prox)
        {
            int aux = vetor[i];
            vetor[i] = vetor[i + 1];
            vetor[i + 1] = aux;
            check_trocas++;
        }
    }
    check_loops++;
    if (check_loops>check_trocas+2) {
        parar = true;
    }
}


for (int i = 0; i < valor; i++)
{
    Console.WriteLine("Valores: " + vetor[i]);
}


// 1 - criar vetor
// 2 - percorrer ele
// 3 - prencher ele com valores aleatórios
// 4 - imprimir os valores