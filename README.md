📱 Celular POO Lab – Abstração, Herança e Polimorfismo em C#

Este projeto foi desenvolvido como parte de um LAB de orientação a objetos (POO) em C#, com o objetivo de demonstrar como aplicar abstração, herança e polimorfismo através da modelagem de um sistema de celulares.

A ideia é permitir que diferentes marcas e modelos possam compartilhar comportamentos comuns, ao mesmo tempo que implementam ações específicas com seus próprios detalhes.

🎯 Objetivos do Projeto

Criar uma classe base abstrata representando um smartphone genérico

Modelar comportamentos comuns como Ligar() e ReceberLigacao()

Implementar o método abstrato InstalarAplicativo() com comportamentos diferentes por marca

Demonstrar herança e polimorfismo

Construir um programa interativo que permita escolher diferentes celulares e instalar apps

🧠 Conceitos de POO trabalhados
Conceito	Descrição
Abstração	Smartphone representa um celular genérico
Herança	Iphone e Nokia herdam de Smartphone
Polimorfismo	InstalarAplicativo() tem comportamento diferente em cada classe derivada
Encapsulamento	Propriedades com private set e protected set

CelularLab/
│
├── Models/
│   ├── Smartphone.cs      # Classe abstrata base
│   ├── Iphone.cs           # Especialização
│   └── Nokia.cs            # Especialização
│
└── Program.cs              # Testes / interação via console


