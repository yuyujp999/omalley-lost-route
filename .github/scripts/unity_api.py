import base64
import json
import os
import urllib.error
import urllib.parse
import urllib.request

BASE = 'https://build-automation.services.api.unity.com/v2'
ORG = '4674257145154'
PROJECT = 'a55627ec-09d8-4b7a-97d4-cb272794dadf'
TARGET = 'omalley-windows-develop'
PATH = f'/orgs/{ORG}/projects/{PROJECT}/buildtargets/{TARGET}'


class SafeRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        destination = urllib.parse.urlparse(newurl)

        if destination.scheme != 'https':
            raise ValueError('Unsafe redirect blocked')

        new = super().redirect_request(
            req, fp, code, msg, headers, newurl
        )

        if new and destination.netloc != urllib.parse.urlparse(req.full_url).netloc:
            new.remove_header('Authorization')
            new.unredirected_hdrs.pop('Authorization', None)

        return new


def request(path, payload=None, binary=False):
    key = os.environ['UNITY_SERVICE_ACCOUNT_KEY_ID']
    secret = os.environ['UNITY_SERVICE_ACCOUNT_SECRET_KEY']

    url = urllib.parse.urljoin(BASE + '/', path.lstrip('/'))
    parsed = urllib.parse.urlparse(url)

    if parsed.scheme != 'https' or parsed.netloc != 'build-automation.services.api.unity.com':
        raise ValueError('Refusing to send credentials to another host')

    token = base64.b64encode(
        (key + ':' + secret).encode()
    ).decode()

    data = None if payload is None else json.dumps(payload).encode()

    req = urllib.request.Request(
        url,
        data=data,
        headers={
            'Authorization': 'Basic ' + token,
            'Content-Type': 'application/json'
        }
    )

    try:
        with urllib.request.build_opener(SafeRedirect()).open(
            req, timeout=90
        ) as response:
            result = response.read()

    except urllib.error.HTTPError as exc:
        raise RuntimeError(
            f'Unity API returned HTTP {exc.code}'
        ) from None

    except urllib.error.URLError:
        raise RuntimeError(
            'Unity API network error; request outcome may be unknown'
        ) from None

    return result if binary else json.loads(result)


def download_artifact(href):
    url = urllib.parse.urljoin(BASE + '/', href)
    parsed = urllib.parse.urlparse(url)

    if parsed.scheme != 'https' or not parsed.hostname:
        raise ValueError('Invalid artifact download URL')

    if parsed.username or parsed.password:
        raise ValueError('Unexpected credentials in download URL')

    if parsed.netloc == 'build-automation.services.api.unity.com':
        return request(url, binary=True)

    req = urllib.request.Request(url, method='GET')

    try:
        with urllib.request.build_opener(SafeRedirect()).open(
            req, timeout=180
        ) as response:
            return response.read()

    except urllib.error.HTTPError as exc:
        raise RuntimeError(
            f'Artifact download returned HTTP {exc.code}'
        ) from None

    except urllib.error.URLError:
        raise RuntimeError(
            'Artifact download network error'
        ) from None