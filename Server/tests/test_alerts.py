import unittest
import test_api as base
from concurrent.futures import ThreadPoolExecutor
import app

class AlertTests(unittest.TestCase):
    setUp=base.ApiTests.setUp
    tearDown=base.ApiTests.tearDown
    register=base.ApiTests.register
    login=base.ApiTests.login
    headers=base.ApiTests.headers
    def test_other_device_stops_same_occurrence_without_changing_document(self):
        work=self.register()
        home=self.login().json()
        key='a'*64
        before=self.client.get('/v1/sync',headers=self.headers(work)).json()
        self.assertEqual(self.client.post('/v1/alerts/status',json={'keys':[key]},headers=self.headers(home)).json(),{'dismissed':[]})
        for _ in range(2):
            self.assertEqual(self.client.post('/v1/alerts/dismiss',json={'keys':[key]},headers=self.headers(work)).status_code,200)
        self.assertEqual(self.client.post('/v1/alerts/status',json={'keys':[key,'b'*64]},headers=self.headers(home)).json(),{'dismissed':[key]})
        after=self.client.get('/v1/sync',headers=self.headers(home)).json()
        self.assertEqual(before,after)
        with app.db() as db:
            self.assertEqual(db.execute('SELECT count(*) FROM alert_dismissals').fetchone()[0],1)
        app.initialize() # receipts survive server restart/migration
        self.assertEqual(self.client.post('/v1/alerts/status',json={'keys':[key]},headers=self.headers(home)).json()['dismissed'],[key])

    def test_account_isolation_and_authorization(self):
        alice=self.register();bob=self.register('bob')
        key='c'*64
        self.assertEqual(self.client.post('/v1/alerts/dismiss',json={'keys':[key]}).status_code,401)
        self.client.post('/v1/alerts/dismiss',json={'keys':[key]},headers=self.headers(alice))
        self.assertEqual(self.client.post('/v1/alerts/status',json={'keys':[key]},headers=self.headers(bob)).json()['dismissed'],[])
        self.client.post('/v1/auth/logout',headers=self.headers(alice))
        self.assertEqual(self.client.post('/v1/alerts/dismiss',json={'keys':[key]},headers=self.headers(alice)).status_code,401)

    def test_validation_bounds_and_batch(self):
        account=self.register();h=self.headers(account)
        for keys in [[],['invalid'],['x'*64],['a'*64]*101]:
            self.assertEqual(self.client.post('/v1/alerts/dismiss',json={'keys':keys},headers=h).status_code,422)
        keys=[format(i,'064x') for i in range(100)]
        self.assertEqual(self.client.post('/v1/alerts/dismiss',json={'keys':keys},headers=h).status_code,200)
        self.assertEqual(self.client.post('/v1/alerts/status',json={'keys':keys},headers=h).json()['dismissed'],keys)

    def test_concurrent_receipts_and_account_deletion(self):
        account=self.register();h=self.headers(account)
        keys=[format(i,'064x') for i in range(5)]
        with ThreadPoolExecutor(max_workers=5) as pool:
            codes=list(pool.map(lambda k:self.client.post('/v1/alerts/dismiss',json={'keys':[k]},headers=h).status_code,keys))
        self.assertEqual(codes,[200]*5)
        self.assertEqual(self.client.post('/v1/alerts/status',json={'keys':keys},headers=h).json()['dismissed'],keys)
        from test_api import PASSWORD
        self.assertEqual(self.client.request('DELETE','/v1/auth/account',json={'password':PASSWORD},headers=h).status_code,204)
        with app.db() as db:
            self.assertEqual(db.execute('SELECT count(*) FROM alert_dismissals').fetchone()[0],0)
