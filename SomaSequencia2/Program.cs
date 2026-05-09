//2. Calcular e exibir a soma dos “N” primeiros valores da sequência abaixo. O valor “N” será digitado, deverá
//ser positivo, mas menor ou igual a 5 (cinco). Caso o valor não satisfaça a restrição, enviar mensagem de
//erro e solicitar o valor novamente.

double soma = 0;

Console.Write("Digite um numero de 1 a 5: ");
int n = int.Parse(Console.ReadLine());
while (n > 5 || n < 0)
{
    Console.Write("Digite um numero de 1 a 5: ");
    n = int.Parse(Console.ReadLine());
}
for (double i = 1; i <= n; i++)
{
    double f = (Math.Pow(i, 2) + 1) / (Math.Pow(i, 3));
    soma += f;
    Console.WriteLine(f);
}
Console.WriteLine(soma);