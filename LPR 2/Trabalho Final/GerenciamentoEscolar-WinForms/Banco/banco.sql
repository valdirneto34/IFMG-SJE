DROP DATABASE IF EXISTS GerenciamentoEscolar;

CREATE DATABASE IF NOT EXISTS GerenciamentoEscolar CHARACTER SET utf8mb4;

USE GerenciamentoEscolar;

CREATE TABLE Aluno (
IdAluno INT AUTO_INCREMENT PRIMARY KEY,
Matricula VARCHAR(20) NOT NULL UNIQUE,
Nome VARCHAR(120) NOT NULL,
DataNascimento DATE NOT NULL,
Email VARCHAR(150) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE Professor (
IdProfessor INT AUTO_INCREMENT PRIMARY KEY,
IdentificacaoFuncional VARCHAR(30) NOT NULL UNIQUE,
Nome VARCHAR(120) NOT NULL,
Email VARCHAR(150) NOT NULL,
AreaAtuacao VARCHAR(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE Disciplina (
IdDisciplina INT AUTO_INCREMENT PRIMARY KEY,
Codigo VARCHAR(20) NOT NULL UNIQUE,
Nome VARCHAR(120) NOT NULL,
CargaHoraria INT NOT NULL CHECK (CargaHoraria >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE MatriculaAluno (
IdAluno INT NOT NULL,
IdDisciplina INT NOT NULL,
PRIMARY KEY (IdAluno, IdDisciplina),
FOREIGN KEY (IdAluno) REFERENCES Aluno(IdAluno),
FOREIGN KEY (IdDisciplina) REFERENCES Disciplina(IdDisciplina)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE VinculoProfessor (
IdProfessor INT NOT NULL,
IdDisciplina INT NOT NULL,
PRIMARY KEY (IdProfessor, IdDisciplina),
FOREIGN KEY (IdProfessor) REFERENCES Professor(IdProfessor),
FOREIGN KEY (IdDisciplina) REFERENCES Disciplina(IdDisciplina)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Usuário da aplicação

CREATE USER IF NOT EXISTS 'app_escola'@'localhost' IDENTIFIED BY 'admin123';
GRANT SELECT, INSERT, UPDATE, DELETE ON GerenciamentoEscolar.* TO 'app_escola'@'localhost';

-- Dados de exemplo

INSERT INTO Aluno (Matricula, Nome, DataNascimento, Email) VALUES
('202601', 'Ana Souza', '2004-03-12', 'ana.souza@aluno.escola.br'),
('202602', 'Bruno Lima', '2003-07-25', 'bruno.lima@aluno.escola.br'),
('202603', 'Carla Alves', '2005-01-08', 'carla.alves@aluno.escola.br'),
('202604', 'Diego Martins', '2004-11-30', 'diego.martins@aluno.escola.br'),
('202605', 'Eduarda Rocha', '2006-05-17', 'eduarda.rocha@aluno.escola.br'),
('202606', 'Fábio Teixeira', '2003-09-02', 'fabio.teixeira@aluno.escola.br'),
('202607', 'Gabriela Moura', '2005-12-21', 'gabriela.moura@aluno.escola.br'),
('202608', 'Heitor Campos', '2004-06-14', 'heitor.campos@aluno.escola.br');

INSERT INTO Professor (IdentificacaoFuncional, Nome, Email, AreaAtuacao) VALUES
('P-104', 'Renata Farias', 'renata.farias@escola.br', 'Computação'),
('P-118', 'Lúcia Melo', 'lucia.melo@escola.br', 'Matemática'),
('P-127', 'João Dias', 'joao.dias@escola.br', 'Física'),
('P-131', 'Marcos Ribeiro', 'marcos.ribeiro@escola.br', 'Banco de Dados'),
('P-140', 'Sílvia Prado', 'silvia.prado@escola.br', 'Engenharia de Software');

INSERT INTO Disciplina (Codigo, Nome, CargaHoraria) VALUES
('LP2', 'Linguagem de Programação II', 80),
('BD1', 'Banco de Dados I', 60),
('POO', 'Programação Orientada a Objetos', 80),
('ES1', 'Engenharia de Software I', 60),
('CAL1', 'Cálculo I', 80),
('FIS1', 'Física I', 60);

INSERT INTO MatriculaAluno (IdAluno, IdDisciplina)
SELECT a.IdAluno, d.IdDisciplina
FROM Aluno a
JOIN Disciplina d ON d.Codigo = 'LP2'
WHERE a.Matricula IN ('202601', '202602', '202603', '202604');

INSERT INTO MatriculaAluno (IdAluno, IdDisciplina)
SELECT a.IdAluno, d.IdDisciplina
FROM Aluno a
JOIN Disciplina d ON d.Codigo = 'BD1'
WHERE a.Matricula IN ('202601', '202603', '202605');

INSERT INTO MatriculaAluno (IdAluno, IdDisciplina)
SELECT a.IdAluno, d.IdDisciplina
FROM Aluno a
JOIN Disciplina d ON d.Codigo = 'POO'
WHERE a.Matricula IN ('202602', '202604', '202605', '202606');

INSERT INTO MatriculaAluno (IdAluno, IdDisciplina)
SELECT a.IdAluno, d.IdDisciplina
FROM Aluno a
JOIN Disciplina d ON d.Codigo = 'ES1'
WHERE a.Matricula IN ('202601', '202606');

INSERT INTO MatriculaAluno (IdAluno, IdDisciplina)
SELECT a.IdAluno, d.IdDisciplina
FROM Aluno a
JOIN Disciplina d ON d.Codigo = 'CAL1'
WHERE a.Matricula IN ('202603', '202605');

INSERT INTO VinculoProfessor (IdProfessor, IdDisciplina)
SELECT p.IdProfessor, d.IdDisciplina
FROM Professor p
JOIN Disciplina d ON d.Codigo IN ('LP2', 'POO')
WHERE p.IdentificacaoFuncional = 'P-104';

INSERT INTO VinculoProfessor (IdProfessor, IdDisciplina)
SELECT p.IdProfessor, d.IdDisciplina
FROM Professor p
JOIN Disciplina d ON d.Codigo = 'CAL1'
WHERE p.IdentificacaoFuncional = 'P-118';

INSERT INTO VinculoProfessor (IdProfessor, IdDisciplina)
SELECT p.IdProfessor, d.IdDisciplina
FROM Professor p
JOIN Disciplina d ON d.Codigo = 'BD1'
WHERE p.IdentificacaoFuncional = 'P-131';

INSERT INTO VinculoProfessor (IdProfessor, IdDisciplina)
SELECT p.IdProfessor, d.IdDisciplina
FROM Professor p
JOIN Disciplina d ON d.Codigo = 'ES1'
WHERE p.IdentificacaoFuncional = 'P-140';