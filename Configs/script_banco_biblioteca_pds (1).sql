

create database biblioteca_pds
    character set utf8mb4
    collate utf8mb4_unicode_ci;

use biblioteca_pds;

create table livros (
    id_liv              int          not null auto_increment,
    titulo_liv          varchar(200) not null,
    autor_liv           varchar(200) not null,
    data_publicacao_liv date         null,
    genero_liv          varchar(100) not null,
    descricao_liv       text         null,
    disponivel_liv      tinyint(1)   not null default 1,
    primary key (id_liv)
);

create table emprestimos (
    id_emp             int           not null auto_increment,
    id_liv             int           not null,
    leitor_emp         varchar(200)  not null,
    matricula_emp      varchar(50)   not null,
    data_retirada_emp  date          not null,
    data_prazo_emp     date          not null,
    data_devolucao_emp date          null,
    observacao_emp     varchar(1000) null,
    devolvido_emp      tinyint(1)    not null default 0,
    primary key (id_emp),
    constraint fk_emprestimo_livro
        foreign key (id_liv) references livros (id_liv)
);

create table processos (
    id_pro          int          not null auto_increment,
    numero_pro      varchar(200) not null,
    data_pro        date         null,
    interessado_pro varchar(200) not null,
    assunto_pro     varchar(300) not null,
    descricao_pro   text         null,
    situacao_pro    varchar(50)  not null,
    primary key (id_pro)
);


insert into livros
    (titulo_liv, autor_liv, data_publicacao_liv, genero_liv, descricao_liv, disponivel_liv)
values
('Dom Casmurro',                   'Machado de Assis',  '1899-01-01', 'Romance',                  'Bentinho narra sua relação com Capitu desde a infância.',                  1),
('Capitães da Areia',              'Jorge Amado',       '1937-01-01', 'Romance social',           'Meninos abandonados que vivem nas ruas de Salvador.',                      0),
('A Revolução dos Bichos',         'George Orwell',     '1945-08-17', 'Fábula política',          'Os animais de uma fazenda se revoltam contra o dono.',                     1),
('Vidas Secas',                    'Graciliano Ramos',  '1938-01-01', 'Romance',                  'Família de retirantes atravessando o sertão nordestino.',                  1),
('Dragon Ball Z',                  'Akira Toriyama',    '1989-04-26', 'Mangá - Ação',             'Goku adulto enfrenta ameaças cada vez mais poderosas.',                    1),
('Diários de uma Apotecária',      'Natsu Hyuuga',      '2012-01-01', 'Mangá - Mistério',         'Uma apotecária resolve mistérios em uma corte inspirada na China antiga.', 1),
('Tengoku Daimakyou',              'Masakazu Ishiguro', '2018-01-01', 'Mangá - Ficção científica','Duas linhas paralelas em um mundo pós-apocalíptico.',                      1),
('Sono Bisque Doll wa Koi wo Suru','Shinichi Fukuda',   '2018-01-01', 'Mangá - Romance',          'Romance escolar entre um aprendiz de bonecas e uma colega cosplayer.',     1);

insert into emprestimos
    (id_liv, leitor_emp, matricula_emp, data_retirada_emp, data_prazo_emp, observacao_emp, devolvido_emp)
values
(2, 'Maria Souza', '2026001', curdate(), date_add(curdate(), interval 14 day), 'Empréstimo de exemplo', 0);

insert into processos
    (numero_pro, data_pro, interessado_pro, assunto_pro, descricao_pro, situacao_pro)
values
('PROC-2026-001', '2026-01-10', 'Joao da Silva', 'Solicitacao de licenca', 'Descricao do processo de exemplo.', 'Aberto');
