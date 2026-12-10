# Catálogo Interativo Mobile 🛍️

Aplicativo mobile responsivo para apresentação de produtos de uma loja online, desenvolvido com **React Native** e **Expo**.

## 📸 Capturas de tela

| Login | Masculino |
|---|---|
| <img src="Login.jpg" alt="Tela de login" width="260"> | <img src="Masculino.jpg" alt="Catálogo masculino" width="260"> |

| Feminino | Detalhes do produto |
|---|---|
| <img src="Feminino.jpg" alt="Catálogo feminino" width="260"> | <img src="Detalhes.jpg" alt="Detalhes do produto" width="260"> |

## 📄 Documentos do trabalho

- [Reflexão Teórica – Catálogo Interativo Mobile (PDF)](Reflex%C3%A3o%20Te%C3%B3rica%20%E2%80%93%20Cat%C3%A1logo%20Interativo%20Mobile.pdf)
- [Screenshots e Funcionalidades – Catálogo Interativo Mobile (PDF)](Screenshots%20e%20Funcionalidades%20%E2%80%93%20Cat%C3%A1logo%20Interativo%20Mobile.pdf)

## Status

Projeto acadêmico funcional: login simulado, catálogo por abas com dados da DummyJSON e tela de detalhes, conforme as funcionalidades abaixo. O login é uma simulação com validação de campos, sem back-end próprio.

## 📱 Funcionalidades

- **Tela de Login** – Simulação de login com validação de campos (e-mail e senha)
- **Listagem de Produtos** – Separada por abas: Masculino e Feminino
- **Detalhes do Produto** – Exibição completa com imagens, preço, desconto, descrição e informações
- **Logout** – Botão para sair e retornar à tela de login, limpando os dados armazenados

## 🛠️ Tecnologias Utilizadas

| Tecnologia | Versão | Uso |
|---|---|---|
| React Native | 0.81.x | Framework mobile |
| Expo | ~54.0 (SDK 54) | Plataforma de desenvolvimento |
| Axios | ^1.x | Consumo de API REST |
| Redux Toolkit | ^2.x | Gerenciamento de estado global |
| React Navigation | ^6.x | Navegação entre telas |

## 📂 Estrutura do Projeto

```
(raiz do repositório)/
├── App.js                          # Ponto de entrada do app
├── src/
│   ├── components/
│   │   └── ProductCard.js          # Componente reutilizável de card
│   ├── navigation/
│   │   └── AppNavigator.js         # Configuração de rotas e navegação
│   ├── screens/
│   │   ├── LoginScreen.js          # Tela de Login
│   │   ├── MaleProductsScreen.js   # Listagem Masculino
│   │   ├── FemaleProductsScreen.js # Listagem Feminino
│   │   └── ProductDetailsScreen.js # Detalhes do Produto
│   ├── services/
│   │   └── api.js                  # Configuração do Axios
│   └── store/
│       ├── index.js                # Configuração do Redux Store
│       ├── authSlice.js            # Slice de autenticação
│       └── productsSlice.js        # Slice de produtos
├── Login.jpg / Masculino.jpg / Feminino.jpg / Detalhes.jpg   # capturas de tela
├── Reflexão Teórica – Catálogo Interativo Mobile.pdf
├── Screenshots e Funcionalidades – Catálogo Interativo Mobile.pdf
├── app.json
├── index.js
├── package.json
└── README.md
```

## 🌐 API Utilizada

**DummyJSON** – [https://dummyjson.com](https://dummyjson.com)

### Endpoints consumidos:

| Endpoint | Descrição |
|---|---|
| `GET /products/category/{categoria}` | Lista produtos por categoria |
| `GET /products/{id}` | Detalhes de um produto específico |

### Categorias:
- **Masculinas:** mens-shirts, mens-shoes, mens-watches
- **Femininas:** womens-bags, womens-dresses, womens-jewellery, womens-shoes, womens-watches

## 🚀 Como Executar

### Pré-requisitos
- Node.js (v18+)
- npm ou yarn
- Expo CLI (`npx expo`)
- Expo Go (app no celular) ou emulador

### Passos

1. Clone este repositório e entre na pasta clonada.

2. Instale as dependências:
```bash
npm install
```

3. Inicie o projeto:
```bash
npx expo start
```

4. Escaneie o QR Code com o app **Expo Go** no celular ou pressione `a` para abrir no emulador Android.

## 📋 Como Usar

1. **Login**: Insira um e-mail válido e uma senha com no mínimo 6 caracteres
2. **Navegação**: Use as abas na parte inferior para alternar entre Masculino 👔 e Feminino 👗
3. **Detalhes**: Toque em qualquer produto para ver informações detalhadas
4. **Logout**: Toque no botão "Sair" no canto superior direito para deslogar

## 👨‍💻 Autor

Emerson – Projeto acadêmico de Mobile Development
