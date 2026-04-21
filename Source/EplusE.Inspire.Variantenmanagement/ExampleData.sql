-- Anweisungstyp 
if not exists(select Id from Anweisungstyp where Bezeichnung='Produktionsanweisung')
	insert into Anweisungstyp(Bezeichnung, RowVersion) values('Produktionsanweisung', 1);

if not exists(select Id from Anweisungstyp where Bezeichnung='Prüfanweisung')
	insert into Anweisungstyp(Bezeichnung, RowVersion) values('Prüfanweisung', 1);

-- Arbeitsplatzgruppe
if not exists(select Id from Arbeitsplatzgruppe where Bezeichnung='Arbeitsplatz Löten')
	insert into Arbeitsplatzgruppe(Bezeichnung, RowVersion) values('Arbeitsplatz Löten', 1);

if not exists(select Id from Arbeitsplatzgruppe where Bezeichnung='Arbeitsplatz Kleben')
	insert into Arbeitsplatzgruppe(Bezeichnung, RowVersion) values('Arbeitsplatz Kleben', 1);

-- Produktgruppe
if not exists(select Id from Produktgruppe where Bezeichnung='HLK')
	insert into Produktgruppe(Bezeichnung, RowVersion) values('HLK', 1);

-- Prozessmodul
if not exists(select Id from Prozessmodul where Bezeichnung='Löten')
	insert into Prozessmodul(Bezeichnung, RowVersion, ArbeitsplatzgruppeId) values('Löten', 1, 
	(select Id from Arbeitsplatzgruppe where Bezeichnung='Löten'));

if not exists(select Id from Prozessmodul where Bezeichnung='Kleben')
	insert into Prozessmodul(Bezeichnung, RowVersion, ArbeitsplatzgruppeId) values('Kleben', 1, 
	(select Id from Arbeitsplatzgruppe where Bezeichnung='Kleben'));

-- Merkmalsgruppe
if not exists(select Id from Merkmalsgruppe where Bezeichnung='Hardware')
	insert into Merkmalsgruppe(Bezeichnung, RowVersion) values('Hardware', 1);

if not exists(select Id from Merkmalsgruppe where Bezeichnung='Software')
	insert into Merkmalsgruppe(Bezeichnung, RowVersion) values('Software', 1);

-- Produktmerkmal
if not exists(select Id from Produktmerkmal where Bezeichnung='Analogausgang')
	insert into Produktmerkmal(Bezeichnung, RowVersion, Laenge, MerkmalsgruppeId) values('Analogausgang', 1, 2,
	(select Id from Merkmalsgruppe where Bezeichnung='Hardware'));

if not exists(select Id from Produktmerkmal where Bezeichnung='Gehäuse')
	insert into Produktmerkmal(Bezeichnung, RowVersion, Laenge, MerkmalsgruppeId) values('Gehäuse', 1, 2,
	(select Id from Merkmalsgruppe where Bezeichnung='Hardware'));

if not exists(select Id from Produktmerkmal where Bezeichnung='Kabellänge')
	insert into Produktmerkmal(Bezeichnung, RowVersion, Laenge, MerkmalsgruppeId) values('Kabellänge', 1, 1,
	(select Id from Merkmalsgruppe where Bezeichnung='Hardware'));

if not exists(select Id from Produktmerkmal where Bezeichnung='Bauform')
	insert into Produktmerkmal(Bezeichnung, RowVersion, Laenge, MerkmalsgruppeId) values('Bauform', 1, 1,
	(select Id from Merkmalsgruppe where Bezeichnung='Hardware'));

if not exists(select Id from Produktmerkmal where Bezeichnung='Abbildungsbereich')
	insert into Produktmerkmal(Bezeichnung, RowVersion, Laenge, MerkmalsgruppeId) values('Abbildungsbereich', 1, 2,
	(select Id from Merkmalsgruppe where Bezeichnung='Software'));

if not exists(select Id from Produktmerkmal where Bezeichnung='Ausgangsprotokoll')
	insert into Produktmerkmal(Bezeichnung, RowVersion, Laenge, MerkmalsgruppeId) values('Ausgangsprotokoll', 1, 1,
	(select Id from Merkmalsgruppe where Bezeichnung='Software'));

if not exists(select Id from Produktmerkmal where Bezeichnung='Messwerteinheit')
	insert into Produktmerkmal(Bezeichnung, RowVersion, Laenge, MerkmalsgruppeId) values('Messwerteinheit', 1, 2,
	(select Id from Merkmalsgruppe where Bezeichnung='Software'));

-- Ausprägung
if not exists(select Id from Auspraegung where Bezeichnung='Vorhanden')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('Vorhanden', 'VO', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Analogausgang'));

if not exists(select Id from Auspraegung where Bezeichnung='Nicht vorhanden')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('Nicht vorhanden', 'NV', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Analogausgang'));

if not exists(select Id from Auspraegung where Bezeichnung='Kunststoff')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('Kunststoff', 'KU', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Gehäuse'));

if not exists(select Id from Auspraegung where Bezeichnung='Metall')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('Metall', 'ME', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Gehäuse'));

if not exists(select Id from Auspraegung where Bezeichnung='1 Meter')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('1 Meter', '1', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Kabellänge'));

if not exists(select Id from Auspraegung where Bezeichnung='2 Meter')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('2 Meter', '2', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Kabellänge'));

if not exists(select Id from Auspraegung where Bezeichnung='Wandmontage')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('Wandmontage', 'W', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Bauform'));

if not exists(select Id from Auspraegung where Bezeichnung='Kanalmontage')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('Kanalmontage', 'K', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Bauform'));

if not exists(select Id from Auspraegung where Bezeichnung='Abbildungsbereich 01')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('Abbildungsbereich 01', '01', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Abbildungsbereich'));

if not exists(select Id from Auspraegung where Bezeichnung='Abbildungsbereich 02')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('Abbildungsbereich 02', '02', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Abbildungsbereich'));

if not exists(select Id from Auspraegung where Bezeichnung='Modbus')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('Modbus', 'M', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Ausgangsprotokoll'));

if not exists(select Id from Auspraegung where Bezeichnung='Bacnet')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('Bacnet', 'B', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Ausgangsprotokoll'));

if not exists(select Id from Auspraegung where Bezeichnung='Metrisch')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('Metrisch', 'ME', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Messwerteinheit'));

if not exists(select Id from Auspraegung where Bezeichnung='Nicht metrisch')
	insert into Auspraegung(Bezeichnung, Bestellcode, RowVersion, Daten, ProduktmerkmalId) values('Nicht metrisch', 'NM', 1, Convert(varbinary(max), ''),
	(select Id from Produktmerkmal where Bezeichnung='Messwerteinheit'));

-- Benutzer
if not exists(select Id from Benutzer where Name='scch.at\wetzlmaier')
	insert into Benutzer(Name, Passwort, Gesperrt, RowVersion) values ('scch.at\wetzlmaier', 'scch.at\wetzlmaier', 0, 1)

-- Status
if not exists(select Id from Status where Bezeichnung='InBearbeitung')
	insert into Status(Bezeichnung, RowVersion) values ('InBearbeitung', 1)
           
-- Produkt
if not exists(select Id from Produkt where Bezeichnung='Wärmesensor')
	insert into Produkt(Bezeichnung, Nummer, Grundpreis, RowVersion, ProduktgruppeId) values ('Wärmesensor', 1234, 0, 1,
	(select Id from Produktgruppe where Bezeichnung='HLK'));

-- Produktversion
if not exists(select Id from Produktversion where Nummer=1 and ProduktId=(select Id from Produkt where Bezeichnung='Wärmesensor'))
	insert into Produktversion(Nummer, Kommentar, RowVersion, ProduktId) values (1, 'Initialversion', 1,
	(select Id from Produkt where Bezeichnung='Wärmesensor'));

-- Statusverlauf
if not exists(select Id from Statusverlauf where ProduktversionId=(select Id from Produktversion where Nummer=1 and ProduktId=(select Id from Produkt where Bezeichnung='Wärmesensor')))
	insert into Statusverlauf(Datum, Kommentar, RowVersion, ProduktversionId, BenutzerId, StatusId) values (GetDate(), 'InBearbeitung', 1,
	(select Id from Produktversion where Nummer=1 and ProduktId=(select Id from Produkt where Bezeichnung='Wärmesensor')),
	(select Id from Benutzer where Name='scch.at\wetzlmaier'),
	(select Id from Status where Bezeichnung='InBearbeitung'));
