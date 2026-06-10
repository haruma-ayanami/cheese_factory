CREATE TABLE Человек (
    ID_Человек INT PRIMARY KEY IDENTITY(1,1),
    Фамилия VARCHAR(100) NOT NULL,
    Имя VARCHAR(100) NOT NULL,
    Отчество VARCHAR(100),
    Телефон VARCHAR(30),
    Адрес VARCHAR(250)
);

CREATE TABLE Должность (
    ID_Должность INT PRIMARY KEY IDENTITY(1,1),
    Название VARCHAR(100) NOT NULL,
    ПроизводственнаяЗона VARCHAR(100) NOT NULL,
    Описание VARCHAR(500)
);

CREATE TABLE Сотрудник (
    ID_Сотрудник INT PRIMARY KEY IDENTITY(1,1),
    ТабельныйНомер VARCHAR(50) NOT NULL,
    ДатаПриема DATE NOT NULL,
    ФлагАктивности VARCHAR(20) NOT NULL,
    FK_Человек INT NOT NULL,
    FK_Должность INT NOT NULL
);

ALTER TABLE Сотрудник
ADD CONSTRAINT FK_Сотрудник_Человек
FOREIGN KEY (FK_Человек) REFERENCES Человек(ID_Человек);

ALTER TABLE Сотрудник
ADD CONSTRAINT FK_Сотрудник_Должность
FOREIGN KEY (FK_Должность) REFERENCES Должность(ID_Должность);

CREATE TABLE Пользователь (
    ID_Пользователь INT PRIMARY KEY IDENTITY(1,1),
    Логин VARCHAR(100) NOT NULL,
    ХешПароля VARCHAR(255) NOT NULL,
    СистемнаяРоль VARCHAR(100) NOT NULL,
    ФлагАктивности VARCHAR(20) NOT NULL,
    FK_Сотрудник INT NOT NULL
);

ALTER TABLE Пользователь
ADD CONSTRAINT FK_Пользователь_Сотрудник
FOREIGN KEY (FK_Сотрудник) REFERENCES Сотрудник(ID_Сотрудник);

CREATE TABLE Корм (
    ID_Корм INT PRIMARY KEY IDENTITY(1,1),
    Название VARCHAR(150) NOT NULL,
    ВидКорма VARCHAR(100) NOT NULL,
    ЕдиницаИзмерения VARCHAR(30) NOT NULL
);

CREATE TABLE СортСыра (
    ID_СортСыра INT PRIMARY KEY IDENTITY(1,1),
    Название VARCHAR(150) NOT NULL,
    СрокВыдержкиВДнях INT NOT NULL,
    КоэффициентВыхода DECIMAL(10,3) NOT NULL,
    Описание VARCHAR(500)
);

CREATE TABLE Сектор (
    ID_Сектор INT PRIMARY KEY IDENTITY(1,1),
    Название VARCHAR(150) NOT NULL,
    Назначение VARCHAR(300) NOT NULL,
    ТипЖивотных VARCHAR(100) NOT NULL,
    ПризнакДойного VARCHAR(20) NOT NULL,
    Описание VARCHAR(500)
);

CREATE TABLE Животное (
    ID_Животное INT PRIMARY KEY IDENTITY(1,1),
    ИнвентарныйНомер VARCHAR(50) NOT NULL,
    Вид VARCHAR(100) NOT NULL,
    Порода VARCHAR(100) NOT NULL,
    Пол VARCHAR(20) NOT NULL,
    ДатаРождения DATE NOT NULL,
    Вес DECIMAL(10,3),
    СостояниеЗдоровья VARCHAR(150) NOT NULL,
    ТекущийСтатус VARCHAR(100) NOT NULL,
    ДатаПоступления DATE NOT NULL,
    FK_Сектор INT NOT NULL
);

ALTER TABLE Животное
ADD CONSTRAINT FK_Животное_Сектор
FOREIGN KEY (FK_Сектор) REFERENCES Сектор(ID_Сектор);

CREATE TABLE ПеремещениеЖивотного (
    ID_ПеремещениеЖивотного INT PRIMARY KEY IDENTITY(1,1),
    ДатаПеремещения DATE NOT NULL,
    Причина VARCHAR(300) NOT NULL,
    Примечание VARCHAR(500),
    FK_Животное INT NOT NULL,
    FK_Сектор_Откуда INT,
    FK_Сектор_Куда INT NOT NULL,
    FK_Сотрудник INT NOT NULL
);

ALTER TABLE ПеремещениеЖивотного
ADD CONSTRAINT FK_ПеремещениеЖивотного_Животное
FOREIGN KEY (FK_Животное) REFERENCES Животное(ID_Животное);

ALTER TABLE ПеремещениеЖивотного
ADD CONSTRAINT FK_ПеремещениеЖивотного_Сектор_Откуда
FOREIGN KEY (FK_Сектор_Откуда) REFERENCES Сектор(ID_Сектор);

ALTER TABLE ПеремещениеЖивотного
ADD CONSTRAINT FK_ПеремещениеЖивотного_Сектор_Куда
FOREIGN KEY (FK_Сектор_Куда) REFERENCES Сектор(ID_Сектор);

ALTER TABLE ПеремещениеЖивотного
ADD CONSTRAINT FK_ПеремещениеЖивотного_Сотрудник
FOREIGN KEY (FK_Сотрудник) REFERENCES Сотрудник(ID_Сотрудник);

CREATE TABLE Рацион (
    ID_Рацион INT PRIMARY KEY IDENTITY(1,1),
    Название VARCHAR(150) NOT NULL,
    КоличествоКорма DECIMAL(10,3) NOT NULL,
    КоличествоРаздачВСутки INT NOT NULL,
    ДатаНачала DATE NOT NULL,
    ДатаОкончания DATE,
    FK_Сектор INT NOT NULL,
    FK_Корм INT NOT NULL
);

ALTER TABLE Рацион
ADD CONSTRAINT FK_Рацион_Сектор
FOREIGN KEY (FK_Сектор) REFERENCES Сектор(ID_Сектор);

ALTER TABLE Рацион
ADD CONSTRAINT FK_Рацион_Корм
FOREIGN KEY (FK_Корм) REFERENCES Корм(ID_Корм);

CREATE TABLE ФактКормления (
    ID_ФактКормления INT PRIMARY KEY IDENTITY(1,1),
    ДатаКормления DATE NOT NULL,
    ВремяКормления VARCHAR(10) NOT NULL,
    ВыданноеКоличество DECIMAL(10,3) NOT NULL,
    Примечание VARCHAR(500),
    FK_Рацион INT NOT NULL,
    FK_Сотрудник INT NOT NULL
);

ALTER TABLE ФактКормления
ADD CONSTRAINT FK_ФактКормления_Рацион
FOREIGN KEY (FK_Рацион) REFERENCES Рацион(ID_Рацион);

ALTER TABLE ФактКормления
ADD CONSTRAINT FK_ФактКормления_Сотрудник
FOREIGN KEY (FK_Сотрудник) REFERENCES Сотрудник(ID_Сотрудник);

CREATE TABLE ВетеринарныйОсмотр (
    ID_ВетеринарныйОсмотр INT PRIMARY KEY IDENTITY(1,1),
    ДатаОсмотра DATE NOT NULL,
    ТипОсмотра VARCHAR(100) NOT NULL,
    ИтоговыйСтатусЗдоровья VARCHAR(150) NOT NULL,
    Назначения VARCHAR(1000),
    Примечание VARCHAR(500),
    FK_Животное INT NOT NULL,
    FK_Сотрудник INT NOT NULL
);

ALTER TABLE ВетеринарныйОсмотр
ADD CONSTRAINT FK_ВетеринарныйОсмотр_Животное
FOREIGN KEY (FK_Животное) REFERENCES Животное(ID_Животное);

ALTER TABLE ВетеринарныйОсмотр
ADD CONSTRAINT FK_ВетеринарныйОсмотр_Сотрудник
FOREIGN KEY (FK_Сотрудник) REFERENCES Сотрудник(ID_Сотрудник);

CREATE TABLE Осеменение (
    ID_Осеменение INT PRIMARY KEY IDENTITY(1,1),
    ДатаОсеменения DATE NOT NULL,
    ГенетическийМатериал VARCHAR(300) NOT NULL,
    РезультатСтельности VARCHAR(100),
    ДатаПроверкиРезультата DATE,
    Примечание VARCHAR(500),
    FK_Животное INT NOT NULL,
    FK_Сотрудник INT NOT NULL
);

ALTER TABLE Осеменение
ADD CONSTRAINT FK_Осеменение_Животное
FOREIGN KEY (FK_Животное) REFERENCES Животное(ID_Животное);

ALTER TABLE Осеменение
ADD CONSTRAINT FK_Осеменение_Сотрудник
FOREIGN KEY (FK_Сотрудник) REFERENCES Сотрудник(ID_Сотрудник);

CREATE TABLE Дойка (
    ID_Дойка INT PRIMARY KEY IDENTITY(1,1),
    ДатаДойки DATE NOT NULL,
    ВремяНачала VARCHAR(10) NOT NULL,
    ВремяОкончания VARCHAR(10),
    Примечание VARCHAR(500),
    FK_Сектор INT NOT NULL,
    FK_Сотрудник INT NOT NULL
);

ALTER TABLE Дойка
ADD CONSTRAINT FK_Дойка_Сектор
FOREIGN KEY (FK_Сектор) REFERENCES Сектор(ID_Сектор);

ALTER TABLE Дойка
ADD CONSTRAINT FK_Дойка_Сотрудник
FOREIGN KEY (FK_Сотрудник) REFERENCES Сотрудник(ID_Сотрудник);

CREATE TABLE Удой (
    ID_Удой INT PRIMARY KEY IDENTITY(1,1),
    ОбъемМолока DECIMAL(10,3) NOT NULL,
    Примечание VARCHAR(500),
    FK_Дойка INT NOT NULL,
    FK_Животное INT NOT NULL
);

ALTER TABLE Удой
ADD CONSTRAINT FK_Удой_Дойка
FOREIGN KEY (FK_Дойка) REFERENCES Дойка(ID_Дойка);

ALTER TABLE Удой
ADD CONSTRAINT FK_Удой_Животное
FOREIGN KEY (FK_Животное) REFERENCES Животное(ID_Животное);

CREATE TABLE ПартияМолока (
    ID_ПартияМолока INT PRIMARY KEY IDENTITY(1,1),
    НомерПартии VARCHAR(50) NOT NULL,
    ДатаФормирования DATE NOT NULL,
    ОбщийОбъем DECIMAL(10,3) NOT NULL,
    КатегорияКачества VARCHAR(100) NOT NULL,
    СтатусПартии VARCHAR(100) NOT NULL,
    ПричинаБрака VARCHAR(500),
    FK_Дойка INT NOT NULL
);

ALTER TABLE ПартияМолока
ADD CONSTRAINT FK_ПартияМолока_Дойка
FOREIGN KEY (FK_Дойка) REFERENCES Дойка(ID_Дойка);

CREATE TABLE ПроизводственнаяПартия (
    ID_ПроизводственнаяПартия INT PRIMARY KEY IDENTITY(1,1),
    НомерПартии VARCHAR(50) NOT NULL,
    ДатаНачала DATE NOT NULL,
    ДатаПлановойГотовности DATE NOT NULL,
    ДатаФактическойГотовности DATE,
    ПлановыйВес DECIMAL(10,3) NOT NULL,
    ФактическийВес DECIMAL(10,3),
    СтатусСозревания VARCHAR(100) NOT NULL,
    СтатусПартии VARCHAR(100) NOT NULL,
    Примечание VARCHAR(500),
    FK_СортСыра INT NOT NULL,
    FK_Сотрудник_Технолог INT NOT NULL,
    FK_Сотрудник_Сыродел INT
);

ALTER TABLE ПроизводственнаяПартия
ADD CONSTRAINT FK_ПроизводственнаяПартия_СортСыра
FOREIGN KEY (FK_СортСыра) REFERENCES СортСыра(ID_СортСыра);

ALTER TABLE ПроизводственнаяПартия
ADD CONSTRAINT FK_ПроизводственнаяПартия_Сотрудник_Технолог
FOREIGN KEY (FK_Сотрудник_Технолог) REFERENCES Сотрудник(ID_Сотрудник);

ALTER TABLE ПроизводственнаяПартия
ADD CONSTRAINT FK_ПроизводственнаяПартия_Сотрудник_Сыродел
FOREIGN KEY (FK_Сотрудник_Сыродел) REFERENCES Сотрудник(ID_Сотрудник);

CREATE TABLE СоставПартииМолока (
    ID_СоставПартииМолока INT PRIMARY KEY IDENTITY(1,1),
    ОбъемМолока DECIMAL(10,3) NOT NULL,
    FK_ПроизводственнаяПартия INT NOT NULL,
    FK_ПартияМолока INT NOT NULL
);

ALTER TABLE СоставПартииМолока
ADD CONSTRAINT FK_СоставПартииМолока_ПроизводственнаяПартия
FOREIGN KEY (FK_ПроизводственнаяПартия) REFERENCES ПроизводственнаяПартия(ID_ПроизводственнаяПартия);

ALTER TABLE СоставПартииМолока
ADD CONSTRAINT FK_СоставПартииМолока_ПартияМолока
FOREIGN KEY (FK_ПартияМолока) REFERENCES ПартияМолока(ID_ПартияМолока);

CREATE TABLE ГотовыйПродукт (
    ID_ГотовыйПродукт INT PRIMARY KEY IDENTITY(1,1),
    НомерУпаковки VARCHAR(50) NOT NULL,
    Вес DECIMAL(10,3) NOT NULL,
    ДатаУпаковки DATE NOT NULL,
    СрокГодностиДо DATE NOT NULL,
    ТекущийСтатус VARCHAR(100) NOT NULL,
    МестоХранения VARCHAR(150) NOT NULL,
    ЦенаУчетная DECIMAL(18,2),
    FK_ПроизводственнаяПартия INT NOT NULL,
    FK_Сотрудник_Упаковщик INT
);

ALTER TABLE ГотовыйПродукт
ADD CONSTRAINT FK_ГотовыйПродукт_ПроизводственнаяПартия
FOREIGN KEY (FK_ПроизводственнаяПартия) REFERENCES ПроизводственнаяПартия(ID_ПроизводственнаяПартия);

ALTER TABLE ГотовыйПродукт
ADD CONSTRAINT FK_ГотовыйПродукт_Сотрудник_Упаковщик
FOREIGN KEY (FK_Сотрудник_Упаковщик) REFERENCES Сотрудник(ID_Сотрудник);

CREATE TABLE Покупатель (
    ID_Покупатель INT PRIMARY KEY IDENTITY(1,1),
    ТипПокупателя VARCHAR(100) NOT NULL,
    Наименование VARCHAR(200) NOT NULL,
    ТипЛица VARCHAR(100),
    ИНН VARCHAR(30),
    КонтактноеЛицо VARCHAR(150),
    Телефон VARCHAR(30),
    Адрес VARCHAR(250),
    ГрафикПоставки VARCHAR(300),
    ФлагАктивности VARCHAR(20) NOT NULL
);

CREATE TABLE Договор (
    ID_Договор INT PRIMARY KEY IDENTITY(1,1),
    НомерДоговора VARCHAR(50) NOT NULL,
    ДатаНачала DATE NOT NULL,
    ДатаОкончания DATE,
    СканДоговора VARCHAR(300),
    Реквизиты VARCHAR(1000),
    СтатусДоговора VARCHAR(100) NOT NULL,
    FK_Покупатель INT NOT NULL
);

ALTER TABLE Договор
ADD CONSTRAINT FK_Договор_Покупатель
FOREIGN KEY (FK_Покупатель) REFERENCES Покупатель(ID_Покупатель);

CREATE TABLE Заказ (
    ID_Заказ INT PRIMARY KEY IDENTITY(1,1),
    НомерЗаказа VARCHAR(50) NOT NULL,
    ДатаЗаказа DATE NOT NULL,
    ДатаПлановойОтгрузки DATE,
    СпособДоставки VARCHAR(100),
    СтатусЗаказа VARCHAR(100) NOT NULL,
    СтатусОплаты VARCHAR(100) NOT NULL,
    СуммаЗаказа DECIMAL(18,2),
    СуммаОплаты DECIMAL(18,2),
    ДатаОплаты DATE,
    Примечание VARCHAR(500),
    FK_Покупатель INT NOT NULL,
    FK_Договор INT,
    FK_Сотрудник_Менеджер INT NOT NULL
);

ALTER TABLE Заказ
ADD CONSTRAINT FK_Заказ_Покупатель
FOREIGN KEY (FK_Покупатель) REFERENCES Покупатель(ID_Покупатель);

ALTER TABLE Заказ
ADD CONSTRAINT FK_Заказ_Договор
FOREIGN KEY (FK_Договор) REFERENCES Договор(ID_Договор);

ALTER TABLE Заказ
ADD CONSTRAINT FK_Заказ_Сотрудник_Менеджер
FOREIGN KEY (FK_Сотрудник_Менеджер) REFERENCES Сотрудник(ID_Сотрудник);

CREATE TABLE ПозицияЗаказа (
    ID_ПозицияЗаказа INT PRIMARY KEY IDENTITY(1,1),
    ЗапрошенныйВес DECIMAL(10,3) NOT NULL,
    КоличествоУпаковок INT,
    ЦенаЗаЕдиницу DECIMAL(18,2),
    СуммаПозиции DECIMAL(18,2),
    FK_Заказ INT NOT NULL,
    FK_СортСыра INT NOT NULL
);

ALTER TABLE ПозицияЗаказа
ADD CONSTRAINT FK_ПозицияЗаказа_Заказ
FOREIGN KEY (FK_Заказ) REFERENCES Заказ(ID_Заказ);

ALTER TABLE ПозицияЗаказа
ADD CONSTRAINT FK_ПозицияЗаказа_СортСыра
FOREIGN KEY (FK_СортСыра) REFERENCES СортСыра(ID_СортСыра);

CREATE TABLE СборкаЗаказа (
    ID_СборкаЗаказа INT PRIMARY KEY IDENTITY(1,1),
    ДатаСборки DATE NOT NULL,
    КоличествоПередано INT NOT NULL,
    ВесПередано DECIMAL(10,3) NOT NULL,
    Примечание VARCHAR(500),
    FK_ПозицияЗаказа INT NOT NULL,
    FK_ГотовыйПродукт INT NOT NULL,
    FK_Сотрудник_Кладовщик INT NOT NULL
);

ALTER TABLE СборкаЗаказа
ADD CONSTRAINT FK_СборкаЗаказа_ПозицияЗаказа
FOREIGN KEY (FK_ПозицияЗаказа) REFERENCES ПозицияЗаказа(ID_ПозицияЗаказа);

ALTER TABLE СборкаЗаказа
ADD CONSTRAINT FK_СборкаЗаказа_ГотовыйПродукт
FOREIGN KEY (FK_ГотовыйПродукт) REFERENCES ГотовыйПродукт(ID_ГотовыйПродукт);

ALTER TABLE СборкаЗаказа
ADD CONSTRAINT FK_СборкаЗаказа_Сотрудник_Кладовщик
FOREIGN KEY (FK_Сотрудник_Кладовщик) REFERENCES Сотрудник(ID_Сотрудник);

CREATE TABLE Отгрузка (
    ID_Отгрузка INT PRIMARY KEY IDENTITY(1,1),
    ДатаОтгрузки DATE NOT NULL,
    СпособДоставки VARCHAR(100) NOT NULL,
    НомерВетСвидетельства VARCHAR(100),
    СтатусОтгрузки VARCHAR(100) NOT NULL,
    ФактическаяСтоимостьДоставки DECIMAL(18,2),
    Примечание VARCHAR(500),
    FK_Заказ INT NOT NULL,
    FK_Сотрудник_Водитель INT,
    FK_Сотрудник_Кладовщик INT NOT NULL
);

ALTER TABLE Отгрузка
ADD CONSTRAINT FK_Отгрузка_Заказ
FOREIGN KEY (FK_Заказ) REFERENCES Заказ(ID_Заказ);

ALTER TABLE Отгрузка
ADD CONSTRAINT FK_Отгрузка_Сотрудник_Водитель
FOREIGN KEY (FK_Сотрудник_Водитель) REFERENCES Сотрудник(ID_Сотрудник);

ALTER TABLE Отгрузка
ADD CONSTRAINT FK_Отгрузка_Сотрудник_Кладовщик
FOREIGN KEY (FK_Сотрудник_Кладовщик) REFERENCES Сотрудник(ID_Сотрудник);

-- Мини-отчет:
-- Количество таблиц: 25.
-- Основные блоки: персонал и доступ, ферма, кормление, ветеринария, осеменение, доение, молочные партии, сыроварня, готовая продукция, продажи, сборка и отгрузка.
-- Основные должности и взаимодействия: ветеринар оформляет осмотры животных; сотрудник по осеменению фиксирует осеменение; оператор доения связан с дойкой и сектором; технолог и сыродел ведут производственную партию; упаковщик фиксируется в готовом продукте; менеджер оформляет заказ; кладовщик собирает заказ и участвует в отгрузке; водитель связан с доставкой.
-- Таблица Покупатель объединяет внешних клиентов и собственные магазины через поле ТипПокупателя.
-- Все даты имеют тип DATE, все цены и суммы имеют тип DECIMAL(18,2), объемы, вес и количество материала имеют тип DECIMAL(10,3).
-- Внешние ключи расположены в конце списка атрибутов каждой таблицы, а ALTER TABLE указан сразу после таблицы, где используется связь.