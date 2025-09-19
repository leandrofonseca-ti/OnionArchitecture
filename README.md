# Arquitetura Onion – Visão Geral das Camadas  

Este projeto segue os princípios da **Arquitetura Onion** para promover:  
- Separação clara de responsabilidades  
- Facilidade de manutenção  
- Flexibilidade para evolução e testes  

---

## Diagrama das Camadas  

```text
         +-------------------+
         |    API            |
         | (Apresentação)    |
         +-------------------+
                   |
                   v
         +-------------------+
         |  Application      |
         | (Casos de Uso)    |
         +-------------------+
                   |
                   v
         +-------------------+
         |    Domain         |
         | (Núcleo do Negócio)|
         +-------------------+
                   ^
                   |
         +-------------------+
         | Infrastructure    |
         | (Repos / Serviços)|
         +-------------------+
```

---

## 1. **Domain (Domínio)**  
- **Responsabilidade**: Define o núcleo do negócio, contendo entidades, enums e regras essenciais.  
- **Exemplos**:  
  - `TransactionCurrency`  
  - `CoinType`  
- **Observação**: Esta camada **não depende** de nenhuma outra.  

---

## 2. **Application (Aplicação)**  
- **Responsabilidade**: Contém os **casos de uso** do sistema, orquestrando as regras de negócio.  
- **Exemplos**:  
  - `CoinApplication`  
  - Interfaces como `IExchangeApplication`  
- **Observação**: Depende apenas da camada **Domain** e de **interfaces de repositórios**.  

---

## 3. **Infrastructure (Infraestrutura)**  
- **Responsabilidade**: Implementa os repositórios, acesso a dados, integrações externas e configurações.  
- **Exemplo**:  
  - `CoinRepository`  
- **Observação**: Depende das **interfaces definidas na camada Application**.  

---

## 4. **API (Apresentação)**  
- **Responsabilidade**: Expor os **endpoints** para comunicação externa (REST, por exemplo), recebendo requisições e retornando DTOs.  
- **Exemplos**:  
  - `ExchangeController`  
  - DTOs como `ExchangeDto`  
  - `Program.cs`  
- **Observação**: Depende das camadas **Application** e **Domain**.  

---

## ✨ Benefícios principais da Onion Architecture neste projeto  
- Domínio isolado e independente de tecnologias externas  
- Facilidade de troca/atualização de infraestrutura sem impactar a regra de negócio  
- Testabilidade melhorada (mocks podem substituir implementações reais facilmente)  
