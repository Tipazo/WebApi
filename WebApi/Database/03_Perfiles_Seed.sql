INSERT INTO Departments (Name, Status)
VALUES 
    ('Human Resources', 'Active'),
    ('Finance', 'Active'),
    ('IT Support', 'Active'),
    ('Marketing', 'Inactive'),
    ('Logistics', 'Active');


INSERT INTO Employees 
(FirstName, LastName, DPI, BirthDate, Gender, HireDate, Status, NIT, Address, DepartmentID)
VALUES
('Carlos', 'García', 1234567890123, '1985-05-10', 'Male', '2015-03-01', 'Active', '1234567-8', 'Zona 1, Ciudad', 1),
('María', 'López', 2345678901234, '1990-07-22', 'Female', '2018-06-15', 'Active', '2345678-9', 'Zona 10, Ciudad', 2),
('José', 'Martínez', 3456789012345, '1978-11-30', 'Male', '2010-01-20', 'Inactive', '3456789-0', 'Mixco, Guatemala', 3),
('Ana', 'Ramírez', 4567890123456, '1995-02-18', 'Female', '2020-08-05', 'Active', '4567890-1', 'Antigua Guatemala', 4),
('Luis', 'Pérez', 5678901234567, '1982-09-09', 'Male', '2012-04-12', 'Active', '5678901-2', 'Zona 18, Ciudad', 5),

('Claudia', 'Santos', 6789012345678, '1988-12-25', 'Female', '2017-10-10', 'Inactive', '6789012-3', 'Quetzaltenango', 1),
('Ricardo', 'Morales', 7890123456789, '1993-03-03', 'Male', '2019-01-01', 'Active', '7890123-4', 'Escuintla', 2),
('Paola', 'Castillo', 8901234567890, '1997-08-14', 'Female', '2021-07-07', 'Active', '8901234-5', 'Zona 14, Ciudad', 3),
('Fernando', 'Cruz', 9012345678901, '1980-04-04', 'Male', '2008-05-15', 'Inactive', '9012345-6', 'Chimaltenango', 4),
('Lucía', 'Mejía', 1123456789012, '1992-10-20', 'Female', '2016-11-11', 'Active', '1123456-7', 'Jalapa', 5),

('Hugo', 'Ortega', 1223456789012, '1986-06-06', 'Male', '2013-09-09', 'Active', '1223456-8', 'Santa Rosa', 1),
('Gabriela', 'Mendoza', 1323456789012, '1991-01-25', 'Female', '2017-02-14', 'Inactive', '1323456-9', 'Huehuetenango', 2),
('David', 'Estrada', 1423456789012, '1984-07-12', 'Male', '2011-12-01', 'Active', '1423456-0', 'Zona 7, Ciudad', 3),
('Mónica', 'Reyes', 1523456789012, '1996-09-30', 'Female', '2022-03-03', 'Active', '1523456-1', 'Amatitlán', 4),
('Jorge', 'Herrera', 1623456789012, '1979-11-11', 'Male', '2009-06-20', 'Inactive', '1623456-2', 'Villa Nueva', 5);