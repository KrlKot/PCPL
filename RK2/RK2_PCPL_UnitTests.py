from pytest import *
from RK2_PCPL import *


def test_query1_finds_procedure_by_prefix():
    procs = [
        Procedure(1, "ArchiveLogs", 100),
        Procedure(2, "BackupDatabase", 200),
    ]
    dbs = [DataBase(10, "DB1")]
    links = [ProceduresOfBase(10, 1), ProceduresOfBase(10, 2)]
    db_dict = {d.DataBaseID: d for d in dbs}
    proc_dict = {p.ProcedureID: p for p in procs}

    result = query1(links, db_dict, proc_dict, "A")

    assert result == [("ArchiveLogs", "DB1")]


def test_query1_returns_empty_for_unknown_prefix():
    procs = [Procedure(1, "ArchiveLogs", 100)]
    dbs = [DataBase(10, "DB1")]
    links = [ProceduresOfBase(10, 1)]
    db_dict = {d.DataBaseID: d for d in dbs}
    proc_dict = {p.ProcedureID: p for p in procs}

    result = query1(links, db_dict, proc_dict, "Z")

    assert result == []


def test_query2_returns_min_runtime_per_database():
    procs = [
        Procedure(1, "ProcA", 100),
        Procedure(2, "ProcB", 300),
    ]
    dbs = [DataBase(10, "DB1")]
    links = [ProceduresOfBase(10, 1), ProceduresOfBase(10, 2)]
    proc_dict = {p.ProcedureID: p for p in procs}

    result = query2(dbs, links, proc_dict)

    assert result == [("DB1", 100)]


def test_query2_handles_database_without_procedures():
    procs = [Procedure(1, "ProcA", 100)]
    dbs = [DataBase(10, "DB1"), DataBase(20, "DB2")]
    links = [ProceduresOfBase(10, 1)]
    proc_dict = {p.ProcedureID: p for p in procs}

    result = query2(dbs, links, proc_dict)

    assert result == [("DB1", 100), ("DB2", None)]


def test_query3_sorts_databases_by_procedure_names():
    procs = [
        Procedure(1, "Zeta", 100),
        Procedure(2, "Alpha", 100),
        Procedure(3, "Beta", 100),
    ]
    dbs = [DataBase(10, "DB_A"), DataBase(20, "DB_B")]
    links = [
        ProceduresOfBase(10, 1),
        ProceduresOfBase(10, 2),
        ProceduresOfBase(20, 3),
    ]
    proc_dict = {p.ProcedureID: p for p in procs}

    result = query3(dbs, links, proc_dict)

    assert result == [("DB_B", ["Beta"]), ("DB_A", ["Zeta", "Alpha"])]
