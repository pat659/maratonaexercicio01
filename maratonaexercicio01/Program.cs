/*. Saudação com Nome 
 Objetivo: Declarar variáveis, usar concatenação e interpolação. 
Descrição: Crie um script que declare uma variável para o nome de 
uma pessoa e exiba uma saudação personalizada, por exemplo: "Olá, 
João! Bem-vindo ao nosso site!". 
Dica: Utilize tanto a concatenação (.) quanto a interpolação dentro de 
uma string com aspas duplas.*/

string nome = "Patricia";

//usando concatenação 
Console.WriteLine("Olá, " + nome + "! Bem-vinda ao nosso site!");

//usando interpolação
Console.WriteLine($"Olá, {nome}! Bem-vinda ao nosso site!");

/* 2. Conversão de Temperatura (Celsius para Fahrenheit)
 Objetivo: Trabalhar com cálculos matemáticos e variáveis. 
Descrição: Crie um script que converta uma temperatura em Celsius 
para Fahrenheit. A fórmula para conversão é:  
Dica: Declare uma constante para armazenar o valor 9/5 e faça o 
cálculo com a variável fornecida.*/

double temperaturaCelsius = 27.5;
const double fatorConversao = 9.0 / 5.0;

double temperaturaFahrenheit = (temperaturaCelsius * fatorConversao) + 32;

Console.WriteLine($"Temperatura em Celsius: {temperaturaCelsius}°C");
Console.WriteLine($"Temperatura em Fahrenheit: {temperaturaFahrenheit}°F");

/* 3. Impressão de Dados do Usuário 
Objetivo: Concatenar e interpolar dados.
Descrição: Crie um script que solicite ao usuário seu nome, idade e
cidade e depois mostre uma mensagem com essas informações.
Exemplo: "Meu nome é João, tenho 25 anos e moro em São Paulo".
Dica: Use tanto concatenação quanto interpolação.*/

string nome2 = "Priscilla";
int idade = 20;
string cidade = "São Paulo";

// Concatenação 
Console.WriteLine("Meu nome é " + nome2 + ", tenho " + idade + " anos e moro em " + cidade + ".");

// Interpolação 
Console.WriteLine($"Meu nome é {nome2}, tenho {idade} anos e moro em {cidade}.");

/* 4. Empréstimo Bancário
Objetivo: Cálculos financeiros e declaração de variáveis.
Descrição: Crie um script que calcule o valor de uma parcela de um
empréstimo, dado o valor total do empréstimo, a taxa de juros e o
número de parcelas. Exemplo de fórmula:
Dica: Utilize variáveis para o valor do empréstimo, a taxa de juros e o
número de parcelas.*/

double valorEmprestimo = 10000.00;
double taxaJuros = 0.2;
int numeroParcelas = 12;

double valorParcela = (valorEmprestimo * (1 + taxaJuros)) / numeroParcelas;

Console.WriteLine($"Valor total do empréstimo: R${valorEmprestimo:F2}");
Console.WriteLine($"Taxa de juros: {taxaJuros * 100}% ao mês");
Console.WriteLine($"Número de parcelas: {numeroParcelas}");
Console.WriteLine($"Valor de cada parcela: R${valorParcela:F2}");

/* 5. Conversor de Moeda
Objetivo: Trabalhar com variáveis, operadores e arredondamento.
Descrição: Crie um script que converta uma quantia em reais para
dólares, com base em uma taxa de câmbio fornecida. Mostre o valor
convertido com 2 casas decimais.
Dica: Use round() para arredondar o valor para 2 casas decimais.*/

double valorEmReais = 500.00;
double taxaCambio = 5.45; // 1 dólar = R$5,45

double valorEmDolares = Math.Round(valorEmReais / taxaCambio, 2);

Console.WriteLine($"Valor em reais: R${valorEmReais:F2}");
Console.WriteLine($"Cotação do dólar: R${taxaCambio}");
Console.WriteLine($"Valor convertido: US${valorEmDolares}");

/* 6 . Calculadora de Desconto
Objetivo: Cálculos matemáticos e uso de variáveis.
Descrição: Crie um script que calcule o valor do desconto de um
produto, dado o preço original e a porcentagem de desconto. Exemplo
de fórmula:
Dica: Use variáveis para armazenar o preço e a porcentagem do
desconto e calcule o valor final.*/

double precoOriginal = 249.90;
double percentualDesconto = 15.00;

double valorDesconto = precoOriginal * (percentualDesconto / 100);
double precoFinal = precoOriginal - valorDesconto;

Console.WriteLine($"Preço original: R${precoOriginal:F2}");
Console.WriteLine($"Desconto: {percentualDesconto}%");
Console.WriteLine($"Valor de desconto: R${valorDesconto:F2}");
Console.WriteLine($"Preço final com desconto: R${precoFinal:F2}");


