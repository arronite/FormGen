'use client';

import { App, Button, Col, Form, Input, Row, Typography } from 'antd';
import { useForm } from 'antd/es/form/Form';
import { EyeInvisibleOutlined, EyeTwoTone } from '@ant-design/icons';
import { useMutation, useQuery } from '@tanstack/react-query';
import { authApi } from '../auth.api';
import { LoginDtoType } from '../auth.types';

const LoginForm = () => {
  const [form] = useForm();
  const { message } = App.useApp();

  const { isPending, isError, data, error, mutateAsync } = useMutation({
    mutationKey: ['login'],
    mutationFn: (loginDto: LoginDtoType) => {
      return authApi.Login(loginDto);
    },
  });

  const OnFinish = async (values: any) => {
    try {
      await mutateAsync(values);
      message.success('Success');
    } catch (error) {
      const { data } = error.response;
      console.log(data);
      message.error(data);
    }
  };

  return (
    <Form
      layout="vertical"
      style={{ minHeight: '400px' }}
      form={form}
      name="login-form"
      onFinish={OnFinish}
    >
      <Form.Item
        name="email"
        label="Email"
        rules={[
          { required: true, message: 'Email is Required' },
          { type: 'email', message: 'Please enter a valid Email.' },
        ]}
      >
        <Input size="large" placeholder="Please enter your email." />
      </Form.Item>

      <Form.Item
        name="password"
        label="Password"
        rules={[{ required: true, message: 'password is Required' }]}
      >
        <Input.Password
          size="large"
          placeholder="Please enter your password."
          iconRender={visible =>
            visible ? <EyeTwoTone /> : <EyeInvisibleOutlined />
          }
        />
      </Form.Item>

      <Form.Item>
        <Typography.Text type="secondary">Forgot your</Typography.Text>
        <Typography.Link> password?</Typography.Link>
      </Form.Item>

      <Form.Item>
        <Row
          style={{ marginBlock: '24px' }}
          gutter={16}
          align={'middle'}
          justify={'center'}
        >
          <Col xs={{ span: 12 }} lg={{ span: 6 }}>
            <Button type="primary" htmlType="submit" style={{ width: '100%' }}>
              Submit
            </Button>
          </Col>

          <Col xs={{ span: 12 }} lg={{ span: 6 }}>
            <Button type="default" htmlType="reset" style={{ width: '100%' }}>
              Reset
            </Button>
          </Col>
        </Row>
      </Form.Item>
    </Form>
  );
};

export default LoginForm;
