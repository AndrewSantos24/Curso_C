using System;

class aula03{
    static void Main(){
        // declarando variavel
        // adicionando valor a variavel
        int num = 0;

        // temos outro tipo de variaveis tambem como o char que e caracter
        // o '' e usado para declarar um char
        char letra = 'c';

        // agora as variaveis do tipo float, sempre no final usamos f para declarar um float
        float valor = 5.3f;

        // agora o referencia o tipo string, conjunto de caracteres, usamos "" para declarar uma string
        string nome = "João";

        // tipo especial usando o operador var, o tipo da variavel e definido automaticamente pelo valor atribuido a ela
        // ou seja uma vez que o valor e atribuido a variavel, o tipo dela e definido automaticamente
        var aux = 25; // o tipo de idade sera int

        // imprimindo as variaveis
        Console.WriteLine("Valor da variavel num: " + num);
        Console.WriteLine("Valor da variavel letra: " + letra);
        Console.WriteLine("Valor da variavel valor: " + valor);
        Console.WriteLine("Valor da variavel nome: " + nome);
        Console.WriteLine("Valor da variavel aux: " + aux);
    }
}